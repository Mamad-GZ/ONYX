using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using ONYX.App.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Models;
using ONYX.App.Services;
using ONYX.App.Services.Lighting;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App;

public sealed class OnyxAppContext : ApplicationContext
{
	private sealed class RgbSessionWindow : NativeWindow, IDisposable
	{
		private readonly Action _cancelled;

		internal RgbSessionWindow(Action cancelled)
		{
			_cancelled = cancelled;
			CreateHandle(new CreateParams
			{
				Caption = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxx(),
				Style = int.MinValue,
				Parent = IntPtr.Zero
			});
		}

		protected override void WndProc(ref Message message)
		{
			try
			{
				RgbCoordinator.HandleSessionEndMessage(message.Msg, message.WParam, _cancelled);
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxY() + ex.GetType().Name);
			}
			base.WndProc(ref message);
		}

		public void Dispose()
		{
			DestroyHandle();
		}
	}

	private sealed class OnyxWakeBoundary : IOnyxWakeBoundary
	{
		private readonly NetworkHelperClient _helper = new NetworkHelperClient();

		public Task<bool> ReadyAsync()
		{
			return _helper.EnsureServiceRunningAsync();
		}

		public async Task<bool> SetAsync(OnyxWakePlan plan)
		{
			(bool Ok, string? Error) allowed = await _helper.SetAllowWakeTimersAsync(enable: true).ConfigureAwait(continueOnCapturedContext: false);
			(bool, string) tuple = await _helper.WakeTaskSetAsync(plan.Id, plan.Time, plan.Days).ConfigureAwait(continueOnCapturedContext: false);
			return allowed.Ok && tuple.Item1;
		}

		public async Task<bool> DeleteAsync(string id)
		{
			return (await _helper.WakeTaskDeleteAsync(id).ConfigureAwait(continueOnCapturedContext: false)).Item1;
		}
	}

	private int _accountDeviceSessionGeneration;

	private bool _accountDeviceLogoutBusy;

	private bool _accountDeviceCleanupPending;

	private bool _accountDeviceSignedOut;

	private readonly AppConfig _config;

	private readonly AgentSettingsService _settingsService;

	private readonly AgentApiClient _api;

	private readonly AccountApiClient _account;

	private readonly AccountSyncService _accountSync;

	private readonly HardwareInfoService _hardware;

	private readonly StartupService _startup;

	private readonly HealthMonitorService _healthMonitor;

	private RgbLcdSysFeeder? _lcdSys;

	private TlLcdBridge? _tlLcd;

	private readonly PerfHistoryService _perfHistory;

	private readonly GameTrackerService _gameTracker;

	private readonly PowerCommandService _powerCommands;

	private readonly GamingDiscoveryService _gamingDiscovery;

	private readonly NetworkEnforcementService _netEnforcement;

	private readonly WindowsBlockService _winBlock;

	private readonly AgentSyncService _agentSync;

	private readonly OverlayService _overlay;

	private readonly HardwareOptimizationService _hwOpt;

	private readonly WindowsDebloatService _debloat;

	private volatile bool _debloatPopupDue;

	private volatile string _debloatPopupKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh();

	private readonly GpuFanCurveService _fanCurve;

	private readonly NetThroughputSampler _netSampler;

	private readonly PowerConditionEngine _cond;

	private readonly EnergyMeterService _energy;

	private readonly LogAlertService _logAlert;

	private readonly NotifyIcon _tray;

	private readonly System.Windows.Forms.Timer _heartbeatTimer;

	private readonly System.Windows.Forms.Timer _updateTimer = new System.Windows.Forms.Timer
	{
		Interval = 21600000
	};

	private readonly System.Windows.Forms.Timer _shWatchTimer = new System.Windows.Forms.Timer
	{
		Interval = 60000
	};

	private readonly Control _uiMarshal = new Control();

	private RegistrationForm? _form;

	private MainWindow? _main;

	private RgbSessionWindow? _rgbSessionWindow;

	private RgbCoordinator? _rgb;

	private RuntimeGateForm? _gate;

	private bool _exiting;

	private bool _pmHooked;

	private UnattendedResumeNotifier? _autoResume;

	private readonly HeartbeatRecoveryKick _hbRecovery = new HeartbeatRecoveryKick();

	private System.Windows.Forms.Timer? _hbRecoveryTimer;

	private bool _hbBusy;

	private DateTime _hbLastAttemptUtc;

	private int _hbFailStreak;

	private const double HbJitterFrac = 0.1;

	private const int KickJitterMs = 8000;

	private readonly Random _rng = new Random();

	private NetworkAvailabilityChangedEventHandler? _netAvailH;

	private NetworkAddressChangedEventHandler? _netAddrH;

	private bool _startedMinimized;

	private DateTime _lastResumeUtc = DateTime.MinValue;

	private readonly object _resumeGate = new object();

	private bool _specsBusy;

	private readonly object _hwLock = new object();

	private HardwareInfo? _hwShared;

	private nint _blockedHwnd;

	private GpuIdentityWatch? _gpuIdWatch;

	private EventHandler? _displayChangedH;

	private volatile bool _debloatStartupBusy;

	private bool _coreDisposed;

	private OnyxWakeEntitlements? _shWakeEntitlements;

	private static readonly bool LocalServicesAlwaysBoot = true;

	private bool AccountWindowBlocked => false;

	public SessionUploadService SessionUpload { get; }

	private async Task LogoutAccountDeviceAsync()
	{
		if (_accountDeviceLogoutBusy || _exiting || _coreDisposed)
		{
			return;
		}
		_accountDeviceSessionGeneration++;
		_accountDeviceSignedOut = true;
		_accountDeviceLogoutBusy = true;
		_accountDeviceCleanupPending = true;
		List<Task> cleanup = new List<Task>();
		try
		{
			_heartbeatTimer.Stop();
			_accountSync.Stop();
			_agentSync.Stop();
			_healthMonitor.Stop();
			_powerCommands.Stop();
			_gamingDiscovery.Stop();
			CancelHeartbeatRecovery();
			RegistrationForm form = _form;
			_form = null;
			if (form != null)
			{
				form.PairingSucceeded -= OnPairingSucceeded;
				form.HiddenToTray -= OnFormHiddenToTray;
				form.PairingFlowFinished -= OnPairingFlowFinished;
				form.Dispose();
			}
			DeviceTokenStore.Clear();
			_settingsService.ClearPairing();
			_settingsService.ClearAccount();
			RuntimeStatus.AccountLoggedIn = false;
			ReconcileOnyxWake();
			_shWatchTimer.Stop();
			MainWindow main = _main;
			_main = null;
			if (main != null && !main.IsDisposed)
			{
				try
				{
					await CleanupAsync(main.StopForAccountLogoutAsync, 3);
				}
				catch (Exception ex)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYT() + ex.GetType().Name);
				}
				finally
				{
					main.Dispose();
				}
			}
			_hwOpt.Stop();
			try
			{
				await CleanupAsync(_gameTracker.StopAsync, 2);
			}
			catch (Exception ex2)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYt() + ex2.GetType().Name);
			}
			try
			{
				await CleanupAsync(() => _netEnforcement.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYg()), 2);
			}
			catch (Exception ex3)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYU() + ex3.GetType().Name);
			}
			try
			{
				await CleanupAsync(() => _winBlock.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYg()), 2);
			}
			catch (Exception ex4)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYu() + ex4.GetType().Name);
			}
		}
		catch (Exception ex5)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYV(), ex5);
		}
		finally
		{
			_ = FinishAccountLogoutCleanupAsync(cleanup);
			_accountDeviceLogoutBusy = false;
			if (!_exiting && !_coreDisposed)
			{
				ShowRegistration(UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYW() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYv());
			}
		}
		async Task CleanupAsync(Func<Task> start, int seconds)
		{
			Task task = start();
			cleanup.Add(task);
			await task.WaitAsync(TimeSpan.FromSeconds(seconds));
		}
	}

	private async Task FinishAccountLogoutCleanupAsync(IEnumerable<Task> cleanup)
	{
		try
		{
			await Task.WhenAll(cleanup);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYS() + ex.GetType().Name);
		}
		finally
		{
			_accountDeviceCleanupPending = false;
		}
	}

	private int JitterHb(int baseMs)
	{
		int num = (int)Math.Clamp((double)baseMs * 0.1, 500.0, 45000.0);
		return Math.Max(1000, baseMs + _rng.Next(-num, num + 1));
	}

	private async Task JitteredKickAsync(Action fire)
	{
		try
		{
			int num = _rng.Next(0, 8001);
			if (num > 0)
			{
				await Task.Delay(num).ConfigureAwait(continueOnCapturedContext: true);
			}
		}
		catch
		{
		}
		try
		{
			fire();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYs() + ex.GetType().Name);
		}
	}

	public OnyxAppContext(string[] args)
	{
		_startedMinimized = StartedMinimized(args);
		_config = AppConfig.Load();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rI() + AppInfo.Version);
		try
		{
			TimeZoneInfo local = TimeZoneInfo.Local;
			TimeSpan utcOffset = local.GetUtcOffset(DateTime.UtcNow);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
			defaultInterpolatedStringHandler.AppendFormatted(local.Id);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ri());
			defaultInterpolatedStringHandler.AppendFormatted((utcOffset < TimeSpan.Zero) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bw() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rJ());
			defaultInterpolatedStringHandler.AppendFormatted(utcOffset, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rj());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			string text5 = defaultInterpolatedStringHandler.ToStringAndClear();
			bool flag = utcOffset != new TimeSpan(3, 30, 0);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rK() + text5 + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rk() : string.Empty));
		}
		catch
		{
		}
		RunMarkerService.Initialize(AppInfo.Version);
		SystemEvents.SessionEnding += OnSessionEnding;
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rL() + _config.EffectiveAgentApiUrl);
		WebView2Runtime.AgentApiUrl = _config.EffectiveAgentApiUrl;
		WebView2Runtime.AccountApiUrl = _config.EffectiveAccountApiUrl;
		_ = _uiMarshal.Handle;
		try
		{
			_rgbSessionWindow = new RgbSessionWindow(delegate
			{
				_rgb?.CancelSystemShutdown();
			});
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rl() + ex.GetType().Name);
		}
		GpuLiveJournal.Enabled = true;
		ISecretProtector protector = new DpapiSecretProtector();
		_settingsService = new AgentSettingsService(protector);
		_accountDeviceSignedOut = DeviceTokenStore.HasSignOutMarker();
		_settingsService.Load();
		Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rM(), ResolveGpuIdentityAtStartup);
		GpuTuneService.JudgeStartupCrashStrike(_settingsService);
		AgentSettings settings = _settingsService.Settings;
		string uiLanguage = settings.UiLanguage;
		if (!(uiLanguage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm()) && !(uiLanguage == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN()))
		{
			bool flag2 = !_settingsService.HadFileAtLoad;
			string text6 = UiLang.Remembered();
			settings.UiLanguage = text6 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN(); // fresh installs default to English
			settings.UiLanguageAsked = true;
			_settingsService.Save();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rn());
			defaultInterpolatedStringHandler2.AppendFormatted(settings.UiLanguage);
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
			defaultInterpolatedStringHandler2.AppendFormatted((text6 != null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rP() : (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ro() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rO()));
			defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		string text7 = InstallationIdentity.Current.ResolveLanguage(_settingsService.Settings.UiLanguage);
		UiLang.Set(text7);
		if (text7 == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN())
		{
			UiLang.Remember(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN());
		}
		LegacyReset.RunIfNeeded(_settingsService);
		ServerEndpointService.Initialize(_config);
		LegState.Prime();
		_api = new AgentApiClient();
		_account = new AccountApiClient();
		ApiClients.Bind(_api, _account);
		BannerStore.Bind(_settingsService);
		_accountSync = new AccountSyncService(_settingsService, _account);
		ServerEndpointService.Switched += delegate(ApiRole role)
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tj(), delegate
			{
				if (role == ApiRole.Agent)
				{
					_api.Breaker?.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYG());
					KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tj());
				}
				else if (role == ApiRole.Account)
				{
					_accountSync.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYG());
					_ = _accountSync.KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tj());
				}
			});
		};
		_logAlert = new LogAlertService(_settingsService, _account);
		_logAlert.Start();
		CrashDumpService.EnsurePolicy();
		if (RunMarkerService.Previous != RunMarkerService.PreviousOutcome.Died)
		{
			CrashDumpService.Prune();
		}
		if (_settingsService.Settings.GpuTuneInProgress && !_settingsService.Settings.GpuTuneSweepDeferred && !GpuIdentityWatch.StartedByRestart)
		{
			_logAlert.ReportAbnormalPreviousSession(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rp());
		}
		else if (RunMarkerService.Previous == RunMarkerService.PreviousOutcome.Died)
		{
			_logAlert.ReportAbnormalPreviousSession(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rQ() + RunMarkerService.PreviousDetail);
		}
		_hardware = new HardwareInfoService();
		_accountSync.FingerprintCollector = () => _hardware.CollectFingerprint();
		_accountSync.SpecsCollector = () => BuildSpecsRequest(CollectHardwareShared(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		_startup = new StartupService();
		_healthMonitor = new HealthMonitorService(_settingsService, _api);
		_healthMonitor.AlertRaised += OnHealthAlertLocal;
		_perfHistory = new PerfHistoryService();
		SessionUpload = new SessionUploadService(_settingsService, _account, _perfHistory);
		_gameTracker = new GameTrackerService(_settingsService, _account, _perfHistory, SessionUpload);
		_powerCommands = new PowerCommandService(_settingsService, _api, _account);
		_netEnforcement = new NetworkEnforcementService(_settingsService, _api);
		_gamingDiscovery = new GamingDiscoveryService(_settingsService, _api, _gameTracker, _netEnforcement);
		_winBlock = new WindowsBlockService(_settingsService)
		{
			GameActive = () => _gameTracker.IsGameActive
		};
		_gameTracker.GameSessionChanged += delegate(bool inGame)
		{
			_ = _winBlock.ReconcileAsync(inGame ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tk() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tK());
		};
		_debloat = new WindowsDebloatService(_settingsService);
		_winBlock.PolicyHeldElsewhere = _debloat.HoldsPolicy;
		_powerCommands.NetworkRestoreHandler = () => RestoreAllNetworkAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tL(), notify: false);
		_powerCommands.NetworkSelfTestHandler = () => _netEnforcement.SelfTestAsync();
		_overlay = new OverlayService(_settingsService, _gameTracker, _healthMonitor, () => _netSampler?.DownMbps, () => _netSampler?.UpMbps);
		_hwOpt = new HardwareOptimizationService(_settingsService, _gameTracker);
		_hwOpt.AttachServiceOwnership(delegate(string svc)
		{
			string text8 = WindowsBlockService.CardForService(svc);
			return (text8 != null && _winBlock.IsOn(text8) && _winBlock.GateOpen) ? text8 : null;
		});
		_fanCurve = new GpuFanCurveService(_healthMonitor, _settingsService);
		_hwOpt.FanCurve = _fanCurve;
		_netSampler = new NetThroughputSampler();
		_cond = new PowerConditionEngine(new ConditionInputs
		{
			NetDownMbps = () => _netSampler.DownMbps,
			NetUpMbps = () => _netSampler.UpMbps,
			CpuLoadPct = () => _healthMonitor.LastCpuLoadPct,
			GpuLoadPct = () => _healthMonitor.LastGpuLoadPct,
			IdleSeconds = IdleMonitor.IdleSeconds,
			GameActive = () => _gameTracker.IsGameActive,
			RecordingActive = delegate
			{
				MainWindow main = _main;
				return main != null && !main.IsDisposed && _main.IsRecordingNow;
			}
		});
		_cond.RuleFired += OnConditionRuleFired;
		_energy = new EnergyMeterService(new PowerInputs
		{
			GpuW = () => NvmlQuery.PowerDrawW() ?? ((double?)_healthMonitor.LastGpuPowerW),
			CpuW = () => _healthMonitor.LastCpuPowerW,
			GameActive = () => _gameTracker.IsGameActive,
			IdleSeconds = IdleMonitor.IdleSeconds,
			Kick = delegate
			{
				_healthMonitor.KickOverlaySensors(1000);
			}
		});
		_agentSync = new AgentSyncService(_settingsService, _api, _powerCommands, _gamingDiscovery, _gameTracker)
		{
			Enforcement = _netEnforcement,
			HealthMonitor = _healthMonitor
		};
		_api.LocalRouteChanged += OnLocalRouteChanged;
		_agentSync.Recovered += delegate
		{
			_ = JitteredKickAsync(delegate
			{
				KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tl());
				_accountSync.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tl());
				_ = _accountSync.KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tl());
			});
		};
		_accountSync.Beat += delegate(AccountHeartbeatResponse d)
		{
			_settingsService.MarkConnected();
			CacheBanners(d.Banners);
		};
		_accountSync.SignedOut += delegate
		{
			RuntimeStatus.AccountLoggedIn = false;
			ShowRegistrationOrNotify(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tM());
		};
		_accountSync.SessionRevoked += delegate
		{
			_ = LogoutAccountDeviceAsync();
		};
		_accountSync.AuthLost += delegate
		{
			DeviceTokenStore.Clear();
			_settingsService.ClearAccount();
			RuntimeStatus.AccountLoggedIn = false;
			ReconcileOnyxWake();
			ShowRegistrationOrNotify(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tN());
		};
		AppActions.RetryConnections = RetryConnectionsNow;
		AppActions.KickTelegramLeg = delegate
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tn(), delegate
			{
				_hbLastAttemptUtc = DateTime.MinValue;
				KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tO());
			});
		};
		AppActions.VerifyPairing = delegate
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.to(), delegate
			{
				KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP());
			});
		};
		AppActions.TelegramPaired = delegate
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tp(), ResumeServicesAfterPairing);
		};
		AppActions.OpenLogin = delegate
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tQ(), delegate
			{
				ShowRegistration(null);
			});
		};
		_powerCommands.ShutdownStarting += delegate
		{
			_agentSync.Stop();
			_heartbeatTimer.Stop();
			_accountSync.Stop();
			_shWatchTimer.Stop();
			_gamingDiscovery.Stop();
			_powerCommands.StopPollingForShutdown();
		};
		if (_settingsService.Settings.AutoStartEnabled)
		{
			_startup.EnsureStartup();
		}
		_tray = new NotifyIcon
		{
			Icon = SafeIcon(),
			Text = AppInfo.DisplayName,
			Visible = true,
			ContextMenuStrip = BuildTrayMenu()
		};
		_tray.MouseClick += delegate(object? _, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				OnTrayIconActivated();
			}
		};
		UiLang.Changed += OnUiLangChanged;
		TelegramBotService.Changed += OnTelegramStateChanged;
		_tray.DoubleClick += delegate
		{
			OnTrayIconActivated();
		};
		_powerCommands.Notify += delegate(string text4)
		{
			TrayTip(5000, text4, ToolTipIcon.Info);
		};
		_netEnforcement.Notify += delegate(string text4)
		{
			TrayTip(5000, text4, ToolTipIcon.Info);
		};
		_ = _netEnforcement.StartupSweepAsync();
		_hwOpt.StartupSweep();
		// keep the "ONYX Telegram Relay" logon task pointed at this folder - a moved
		// install otherwise pops a wscript "Can not find script file" dialog at boot
		Task.Run((Action)TelegramBotService.EnsureRelayTaskRegistered);
		// a Windows shutdown can trip the RGB crash breaker ("RGB detection was paused
		// to protect the app") — recover automatically instead of leaving RGB dark
		Task.Run((Action)AutoRecoverRgbAfterShutdownTrip);
		// users who unzip and run ONYX.exe directly never ran the shortcut
		// script - keep the Start Menu / Desktop shortcuts in shape ourselves
		Task.Run((Action)AppShortcuts.Ensure);
		_winBlock.Start();
		_heartbeatTimer = new System.Windows.Forms.Timer
		{
			Interval = JitterHb(_config.HeartbeatIntervalSeconds * 1000)
		};
		_heartbeatTimer.Tick += async delegate
		{
			try
			{
				await SendHeartbeatAsync();
			}
			catch (Exception ex5)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxy() + ex5.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex5.Message);
			}
			try
			{
				await SessionUpload.FlushAsync();
			}
			catch (Exception ex6)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxZ() + ex6.GetType().Name);
			}
		};
		_shWatchTimer.Tick += delegate
		{
			try
			{
				ReconcileOnyxWake();
				LegState.Prime();
			}
			catch (Exception ex4)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tq() + ex4.GetType().Name);
			}
		};
		_netAvailH = delegate
		{
			KickBothLegs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tR());
		};
		_netAddrH = delegate
		{
			KickBothLegs(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tr());
		};
		NetworkChange.NetworkAvailabilityChanged += _netAvailH;
		NetworkChange.NetworkAddressChanged += _netAddrH;
		// GitHub update feed: surface the result of the last update attempt
		// (written by ONYX.Updater.exe) before the first check can overwrite it,
		// then enable the periodic background check (6 h) - check-only, the
		// download/install always stays on an explicit user click.
		GitHubUpdates.ConsumeLastResult();
		_updateTimer.Start();
		_updateTimer.Tick += async delegate
		{
			try
			{
				await CheckForUpdatesAsync(auto: true);
			}
			catch (Exception ex3)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxz() + ex3.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex3.Message);
			}
		};
		// A short delayed startup check closes the gap before the first 6-hour
		// timer tick. It is auto/debounced and never downloads or installs.
		_ = Task.Run(async () =>
		{
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(5));
				await CheckForUpdatesAsync(auto: true);
			}
			catch
			{
			}
		});
		AgentSettings settings2 = _settingsService.Settings;
		bool flag3 = !string.IsNullOrEmpty(_settingsService.GetDeviceToken());
		bool flag4 = settings2.IsPaired && flag3;
		bool flag6 = (RuntimeStatus.AccountLoggedIn = AccountLoggedIn());
		if (flag6 && !_settingsService.Settings.AccountEverLoggedIn)
		{
			_settingsService.Settings.AccountEverLoggedIn = true;
			_settingsService.Save();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rq());
		}
		if (LocalServicesAlwaysBoot || flag4 || flag6)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(40, 3);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rR());
			defaultInterpolatedStringHandler3.AppendFormatted(flag6);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rr());
			defaultInterpolatedStringHandler3.AppendFormatted(flag4);
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rS());
			defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rs());
			defaultInterpolatedStringHandler3.AppendFormatted(_startup.GetStartupStatus());
			LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rt(), _healthMonitor.Start);
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rU(), _gameTracker.Start);
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ru(), _powerCommands.Start);
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rV(), _gamingDiscovery.Start);
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rW(), _hwOpt.Start);
			string carriedDebloatPopup = GpuIdentityWatch.CarriedDebloatPopup;
			if (carriedDebloatPopup != null && carriedDebloatPopup.Length > 0)
			{
				_debloatPopupKind = carriedDebloatPopup;
				_debloatPopupDue = true;
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rw() + carriedDebloatPopup + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rX());
			}
			_debloatStartupBusy = true;
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rx(), delegate
			{
				Task.Run(async delegate
				{
					try
					{
						_debloat.LogStartupSnapshot();
						if (await _debloat.ReassertAtStartupAsync().ConfigureAwait(continueOnCapturedContext: false))
						{
							_debloatPopupKind = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh();
							_debloatPopupDue = true;
							_main?.ShowDebloatReapplyPopup(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh());
						}
					}
					catch (Exception ex2)
					{
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYA() + ex2.Message);
					}
					finally
					{
						_debloatStartupBusy = false;
					}
				});
			});
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rY(), _cond.Start);
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ry(), _energy.Start);
			Boot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rZ(), StartRgb);
			TelegramCommandRouter.Bind(_settingsService);
			TelegramCommands.Init(new TelegramCommands.Deps
			{
				Settings = _settingsService,
				Health = _healthMonitor,
				GameTracker = _gameTracker,
				Power = _powerCommands,
				NetEnforce = _netEnforcement,
				Overlay = _overlay,
				NetDown = () => _netSampler.DownMbps,
				NetUp = () => _netSampler.UpMbps
			});
			Boot("telegram", delegate
			{
				TelegramBotService.Start(_settingsService);
			});
			Boot("helper", delegate
			{
				// bring the helper service back up after every app start (it is
				// stopped again on app exit so nothing ONYX keeps running)
				_ = Task.Run(() => new NetworkHelperClient().EnsureServiceRunningAsync());
			});
			Boot("fancontrol", StartFanControlAtStartup);
			_shWatchTimer.Start();
			ReconcileOnyxWake();
			HookPowerNotifications();
			if (!StartedMinimized(args))
			{
				ShowMainWindow();
			}
			else
			{
				_gameTracker.GameSessionChanged += OnGameSessionChangedForWarmup;
			}
		}
		else
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SB());
			ShowMainWindow();
		}
		HardwareReport.LogOnce(_healthMonitor, _gameTracker, _fanCurve);
		StartGpuIdentityWatchIfHeld();
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny());
	}

	// The RGB crash breaker pauses RGB detection for 24 h after two unclean helper
	// ends within 10 minutes. A Windows shutdown/reboot that kills the helper
	// mid-stop is not a crash, so when the previous run ended with a shutdown or an
	// intentional restart, recover automatically (same path as the "Recover and
	// detect again" button). Trip causes that look like real crashes are left for
	// manual recovery.
	private void AutoRecoverRgbAfterShutdownTrip()
	{
		try
		{
			RunMarkerService.PreviousOutcome prev = RunMarkerService.Previous;
			if (prev != RunMarkerService.PreviousOutcome.WindowsShutdown && prev != RunMarkerService.PreviousOutcome.IntentionalRestart)
			{
				return;
			}
			for (int i = 0; i < 24; i++)
			{
				System.Threading.Thread.Sleep(5000);
				RgbCoordinator? rgb = _rgb;
				if (rgb == null)
				{
					return;
				}
				rgb.RequestRecovery();
				var ws = rgb.BuildWebState();
				// done once the live status says the breaker is no longer tripping
				if (ws != null && ws.Helper == "ok" && ws.OffReason != "crash_breaker")
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("rgb: crash-breaker auto-recovery skipped: " + ex.GetType().Name);
		}
	}

	private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
	{
		if (e.Mode == PowerModes.Suspend)
		{
			try
			{
				_energy.Flush();
				return;
			}
			catch
			{
				return;
			}
		}
		if (e.Mode == PowerModes.Resume)
		{
			HandleResume(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sb());
		}
	}

	private void OnAutomaticResume()
	{
		HandleResume(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SC());
	}

	private void HookPowerNotifications()
	{
		if (_pmHooked)
		{
			return;
		}
		SystemEvents.PowerModeChanged += OnPowerModeChanged;
		_pmHooked = true;
		try
		{
			_autoResume = new UnattendedResumeNotifier();
			_autoResume.AutomaticResume += OnAutomaticResume;
			if (!_autoResume.Start())
			{
				_autoResume.Dispose();
				_autoResume = null;
			}
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sc());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			_autoResume = null;
		}
	}

	private void HandleResume(string source)
	{
		lock (_resumeGate)
		{
			DateTime utcNow = DateTime.UtcNow;
			if ((utcNow - _lastResumeUtc).TotalSeconds < 8.0)
			{
				return;
			}
			_lastResumeUtc = utcNow;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SD() + source + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		_rgb?.OnResume();
		GpuLiveJournal.NoteWake(source);
		_hwOpt?.NoteResume(source);
		PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU(), delegate
		{
			ReconcileOnyxWake();
			KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU());
			_accountSync.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU());
			_api.Breaker?.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU());
			_ = _accountSync.KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pU());
		});
		bool flag = false;
		bool flag2 = false;
		try
		{
			List<WakeSchedule> wakeSchedules = _settingsService.Settings.WakeSchedules;
			if (wakeSchedules != null)
			{
				foreach (WakeSchedule item in wakeSchedules)
				{
					if (item.Enabled)
					{
						flag = true;
						break;
					}
				}
			}
			flag2 = _settingsService.Settings.WakeTestAtUtc.HasValue;
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sd() + ex.Message);
		}
		if (flag2)
		{
			VerifyWakeTestAsync();
		}
		if (flag || flag2)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SE() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Se() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + (flag2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sf());
			DisplayWaker.HoldAwake();
			WakeDisplayRepeated();
		}
	}

	private void VerifyWakeTestAsync()
	{
		DateTime? target = _settingsService.Settings.WakeTestAtUtc;
		if (!target.HasValue)
		{
			return;
		}
		if (DateTime.UtcNow < target.Value.AddMinutes(-1.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(62, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SG());
			defaultInterpolatedStringHandler.AppendFormatted(target, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SH());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			return;
		}
		bool stale = DateTime.UtcNow > target.Value.AddMinutes(30.0);
		WakeDiagnosticsService diag = new WakeDiagnosticsService();
		Task.Delay(TimeSpan.FromSeconds(15.0)).ContinueWith(delegate
		{
			diag.RefreshAsync(delegate
			{
				try
				{
					if (diag.ReadFailed)
					{
						_settingsService.Settings.WakeTestAtUtc = null;
						_settingsService.Save();
						LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYH());
					}
					else
					{
						WakeEvent wakeEvent = diag.Cached.FirstOrDefault((WakeEvent e) => e.Kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Bys() && e.Ours && Math.Abs((e.WhenLocal.ToUniversalTime() - target.Value).TotalMinutes) <= 3.0);
						_settingsService.Settings.WakeTestAtUtc = null;
						_settingsService.Save();
						if (wakeEvent == null && stale)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(80, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYh());
							defaultInterpolatedStringHandler2.AppendFormatted(target, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYI());
							LogService.Warn(defaultInterpolatedStringHandler2.ToStringAndClear());
						}
						else if (wakeEvent != null)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(48, 2);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYi());
							defaultInterpolatedStringHandler3.AppendFormatted(wakeEvent.WhenLocal, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV());
							defaultInterpolatedStringHandler3.AppendFormatted(wakeEvent.Source);
							defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
							PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYJ(), delegate
							{
								TrayTip(8000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYk(), ToolTipIcon.Info);
							});
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(65, 1);
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYj());
							defaultInterpolatedStringHandler4.AppendFormatted(target, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sg());
							defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dnK());
							LogService.Warn(defaultInterpolatedStringHandler4.ToStringAndClear());
							PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYJ(), delegate
							{
								TrayTip(9000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYL(), ToolTipIcon.Warning);
							});
						}
					}
				}
				catch (Exception ex)
				{
					LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYK() + ex.Message);
				}
			}, 0);
		});
	}

	private static async void WakeDisplayRepeated()
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				DisplayWaker.WakeDisplay();
			}
			catch
			{
			}
			try
			{
				await Task.Delay((i == 0) ? 1500 : 2500).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch
			{
			}
		}
	}

	private void OnConditionRuleFired(PowerRule rule)
	{
		try
		{
			_uiMarshal.BeginInvoke(delegate
			{
				try
				{
					EnsureMainWindow(show: false);
					if (_main != null && !_main.IsDisposed)
					{
						_main.EnqueueRuleAction(rule);
						string text = ((rule.Op == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enu() : ((rule.Op == 2) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.env() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.enV()));
						TrayTip(9000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYl() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYM(), ToolTipIcon.Warning);
					}
				}
				catch (Exception ex2)
				{
					LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYm(), ex2);
				}
			});
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sh(), ex);
		}
	}

	private static Icon SafeIcon()
	{
		try
		{
			return AppIconProvider.Load();
		}
		catch
		{
			return SystemIcons.Application;
		}
	}

	private ContextMenuStrip BuildTrayMenu()
	{
		ContextMenuStrip menu = GcMenu.Create();
		FillTrayMenu(menu);
		menu.Opening += delegate
		{
			FillTrayMenu(menu);
		};
		System.Windows.Forms.Timer tick = new System.Windows.Forms.Timer
		{
			Interval = 500
		};
		tick.Tick += delegate
		{
			RefreshTrayRecRow(menu);
		};
		menu.Opened += delegate
		{
			tick.Start();
		};
		menu.Closed += delegate
		{
			tick.Stop();
		};
		menu.Disposed += delegate
		{
			tick.Dispose();
		};
		return menu;
	}

	private TrayMenuState TrayState()
	{
		AgentSettings settings = _settingsService.Settings;
		bool canEnter = !SignedOutOfAccount() && ((settings.IsPaired && !string.IsNullOrEmpty(_settingsService.GetDeviceToken())) || AccountLoggedIn());
		TrayConn conn = TrayMenuPlan.Conn(tgFresh: TelegramAlive(), canEnter: canEnter, accountLoggedIn: RuntimeStatus.AccountLoggedIn, irFresh: MainWindow.StampIsFresh(settings.LastSuccessfulConnectionUtc), irFail: RuntimeStatus.AccountFailStreak, tgFail: RuntimeStatus.TelegramFailStreak);
		MainWindow main = _main;
		MainWindow mainWindow = ((main != null && !main.IsDisposed) ? main : null);
		(uint, uint) tuple = MainWindow.RecordHotkeyOf(settings.RecorderPrefsJson);
		return new TrayMenuState(RecHotkey: TrayMenuPlan.HotkeyHint(tuple.Item1, tuple.Item2), CanEnter: canEnter, Conn: conn, NetRestricted: _netEnforcement.AppliedCount > 0 || _winBlock.AppliedCount > 0, Rec: mainWindow?.RecorderStateNow, RecSec: mainWindow?.RecorderElapsedSec ?? 0.0, OverlayOn: _overlay.Enabled, RgbOn: RgbLightingOn());
	}

	private bool RgbLightingOn()
	{
		RgbCoordinator rgb = _rgb ?? RgbCoordinator.Shared;
		if (rgb != null)
		{
			return rgb.Scene.On;
		}
		return _settingsService.Settings.Rgb.Scene?.On ?? true;
	}

	private bool TelegramAlive()
	{
		MainWindow main = _main;
		if (main != null && !main.IsDisposed)
		{
			return main.TelegramLooksAlive();
		}
		AgentSettings settings = _settingsService.Settings;
		if (TelegramBotService.IsConfigured(settings))
		{
			return TelegramBotService.ActiveChatIdOf(settings).Length > 0;
		}
		return false;
	}

	private void OnTelegramStateChanged()
	{
		try
		{
			ContextMenuStrip contextMenuStrip = _tray?.ContextMenuStrip;
			if (contextMenuStrip != null && !contextMenuStrip.IsDisposed)
			{
				if (contextMenuStrip.InvokeRequired)
				{
					contextMenuStrip.BeginInvoke(OnTelegramStateChanged);
				}
				else
				{
					FillTrayMenu(contextMenuStrip);
				}
			}
		}
		catch (Exception ex)
		{
			LogService.WarnException("tray.telegram", ex);
		}
	}

	private void FillTrayMenu(ContextMenuStrip menu)
	{
		try
		{
			string trayTheme = UiThemes.Normalize(_settingsService.Settings.UiTheme);
			GcMenu.P = GcMenu.TrayPalette(trayTheme, trayTheme == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SI());
			List<ToolStripItem> list = menu.Items.Cast<ToolStripItem>().ToList();
			menu.Items.Clear();
			foreach (ToolStripItem item in list)
			{
				item.Dispose();
			}
			Icon appIcon = SafeIcon();
			foreach (TrayEntry item2 in TrayMenuPlan.Build(TrayState()))
			{
				menu.Items.Add(TrayItem(item2, OnTrayEntryClicked, appIcon));
			}
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Si(), ex);
		}
	}

	internal static ToolStripItem TrayItem(TrayEntry e, Action<string> click, Icon? appIcon)
	{
		Icon appIcon2 = appIcon;
		if (e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SJ())
		{
			return GcMenu.Separator();
		}
		if (e.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sj())
		{
			GcMenuHeader gcMenuHeader = new GcMenuHeader(AppInfo.DisplayName, UiLang.T(e.Text), e.Tone, appIcon2);
			gcMenuHeader.Click += delegate
			{
				click(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sj());
			};
			return gcMenuHeader;
		}
		TrayEntry[] children = e.Children;
		if (children != null)
		{
			return GcMenu.Sub(e.Text, e.Icon, children.Select((TrayEntry k) => TrayItem(k, click, appIcon2)).ToArray());
		}
		GcMenuItem gcMenuItem = GcMenu.Item(e.Text, delegate
		{
			click(e.Key);
		}, e.Icon, e.Hint, e.Tone);
		gcMenuItem.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SK() + e.Key;
		gcMenuItem.Switch = e.Switch;
		gcMenuItem.Badge = e.Badge;
		gcMenuItem.Enabled = e.Enabled;
		return gcMenuItem;
	}

	private void OnTrayEntryClicked(string key)
	{
		if (key == null)
		{
			return;
		}
		switch (key.Length)
		{
		case 6:
			switch (key[0])
			{
			case 'h':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sj())
				{
					OnTrayIconActivated();
				}
				break;
			case 'f':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sk())
				{
					OpenRecordingsFolder();
				}
				break;
			}
			break;
		case 7:
			switch (key[0])
			{
			case 'u':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SL())
				{
					_ = RestoreAllNetworkAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SP());
				}
				break;
			case 'o':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl())
				{
					_overlay.ToggleFromTray();
					SetTraySwitch(_tray?.ContextMenuStrip, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(), _overlay.Enabled);
				}
				break;
			case 's':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SM())
				{
					OpenMainTab(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SM());
				}
				break;
			}
			break;
		case 3:
			switch (key[0])
			{
			case 'r':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sm())
				{
					OnTrayRecordClicked();
				}
				else if (key == TrayMenuPlan.RgbKey)
				{
					OnTrayRgbClicked();
				}
				break;
			case 'f':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SN())
				{
					OnFpsSelfTestAsync();
				}
				break;
			case 'n':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sn())
				{
					_ = OnNetworkSelfTestClickedAsync();
				}
				break;
			}
			break;
		case 4:
			switch (key[0])
			{
			case 'c':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SO())
				{
					OnCopyErrorReport(fromTray: true);
				}
				break;
			case 'e':
				if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.So())
				{
					ExitApp();
				}
				break;
			}
			break;
		case 5:
			break;
		case 8:
			if (key == TrayMenuPlan.SettingsKey)
			{
				ShowMainWindow();
				MainWindow main = _main;
				if (main != null && !main.IsDisposed)
				{
					main.NavigateToTab(TrayMenuPlan.SettingsKey);
				}
			}
			break;
		}
	}

	private void RefreshTrayRecRow(ContextMenuStrip menu)
	{
		if (menu.Items[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SQ()] is GcMenuItem gcMenuItem)
		{
			MainWindow main = _main;
			if (main != null && !main.IsDisposed && main.RecorderStateNow.GetValueOrDefault() == RecorderService.RecState.Recording)
			{
				string text = TrayMenuPlan.Elapsed(main.RecorderElapsedSec);
				if (!(text == gcMenuItem.Hint))
				{
					gcMenuItem.Hint = text;
					gcMenuItem.Invalidate();
				}
			}
		}
		SetTraySwitch(menu, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(), _overlay.Enabled);
		SetTraySwitch(menu, TrayMenuPlan.RgbKey, RgbLightingOn());
	}

	private static void SetTraySwitch(ContextMenuStrip? menu, string key, bool on)
	{
		if (menu?.Items[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SK() + key] is GcMenuItem gcMenuItem && gcMenuItem.Switch is bool flag && flag != on)
		{
			gcMenuItem.Switch = on;
			gcMenuItem.Invalidate();
		}
	}

	private void OnTrayRecordClicked()
	{
		try
		{
			if (_main == null || _main.IsDisposed)
			{
				if (WebView2Runtime.Detect().State != WebView2Runtime.RuntimeState.Ok)
				{
					OpenMainTab(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq());
					return;
				}
				EnsureMainWindow(show: false);
			}
			if (_main != null && !_main.IsDisposed && _main.ToggleRecordingFromTray() == MainWindow.TrayRecResult.Refused)
			{
				OpenMainTab(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sq());
			}
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SR(), ex);
		}
	}

	private void OnTrayRgbClicked()
	{
		try
		{
			RgbCoordinator rgb = _rgb ?? RgbCoordinator.Shared;
			if (rgb == null)
			{
				return;
			}
			RgbScene scene = rgb.Scene;
			bool next = !scene.On;
			rgb.Commit(scene.WithOn(next), rgb.WebRev + 1);
			SetTraySwitch(_tray?.ContextMenuStrip, TrayMenuPlan.RgbKey, next);
		}
		catch (Exception ex)
		{
			LogService.WarnException("tray.rgb", ex);
		}
	}

	private void OpenMainTab(string tab)
	{
		OnTrayIconActivated();
		MainWindow main = _main;
		if (main != null && !main.IsDisposed && main.Visible)
		{
			main.NavigateToTab(tab);
		}
	}

	private void OpenRecordingsFolder()
	{
		try
		{
			MainWindow main = _main;
			string text = ((main != null && !main.IsDisposed) ? RecorderService.OutputDir : (MainWindow.RecorderOutDirOf(_settingsService.Settings.RecorderPrefsJson) ?? RecorderService.OutputDir));
			Directory.CreateDirectory(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sr()));
			Directory.CreateDirectory(Path.Combine(text, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SS()));
			Process.Start(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ss(), text);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ST() + ex.GetType().Name);
		}
	}

	private async Task<PowerActionResult> RestoreAllNetworkAsync(string reason, bool notify = true)
	{
		await _winBlock.RestoreAllAsync(reason);
		PowerActionResult result = await _netEnforcement.EmergencyRestoreAsync(reason);
		if (notify)
		{
			TrayTip(5000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DFA(), ToolTipIcon.Info);
		}
		return result;
	}

	private void TrayTip(int timeoutMs, string text, ToolTipIcon icon)
	{
		if (!_settingsService.Settings.TrayNotificationsEnabled)
		{
			return;
		}
		try
		{
			_tray.ShowBalloonTip(timeoutMs, AppInfo.DisplayName, UiLang.T(text), icon);
		}
		catch
		{
		}
	}

	private void OnHealthAlertLocal(AlertLogItem item)
	{
		if (_gameTracker.IsGameActive || !_settingsService.Settings.AlertWindowsNotifyOn)
		{
			return;
		}
		string type = item.Type;
		string text;
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SU()))
			{
				if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Su()))
				{
					if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SV()))
					{
						if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JI()))
						{
							if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sv())
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sz());
								defaultInterpolatedStringHandler.AppendFormatted(item.Drive);
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sA());
								defaultInterpolatedStringHandler.AppendFormatted(item.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
								defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sa());
								text = defaultInterpolatedStringHandler.ToStringAndClear();
							}
							else
							{
								text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sB() + item.Type;
							}
						}
						else
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(19, 1);
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sy());
							defaultInterpolatedStringHandler2.AppendFormatted(item.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
							defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SZ());
							text = defaultInterpolatedStringHandler2.ToStringAndClear();
						}
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(20, 1);
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SY());
						defaultInterpolatedStringHandler3.AppendFormatted(item.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
						defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sw());
						text = defaultInterpolatedStringHandler3.ToStringAndClear();
					}
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(30, 1);
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sx());
					defaultInterpolatedStringHandler4.AppendFormatted(item.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
					defaultInterpolatedStringHandler4.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sw());
					text = defaultInterpolatedStringHandler4.ToStringAndClear();
				}
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(25, 1);
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SX());
				defaultInterpolatedStringHandler5.AppendFormatted(item.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
				defaultInterpolatedStringHandler5.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sw());
				text = defaultInterpolatedStringHandler5.ToStringAndClear();
			}
		}
		else
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler6 = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SW());
			defaultInterpolatedStringHandler6.AppendFormatted(item.Value, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bs());
			defaultInterpolatedStringHandler6.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sw());
			text = defaultInterpolatedStringHandler6.ToStringAndClear();
		}
		string text2 = text;
		ToolTipIcon tipIcon = ((item.Severity == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sb()) ? ToolTipIcon.Error : ToolTipIcon.Warning);
		try
		{
			_tray.ShowBalloonTip(6000, AppInfo.DisplayName, UiLang.T(text2), tipIcon);
		}
		catch
		{
		}
		TelegramBotService.SendNow(_settingsService.Settings, text2);
	}

	private void OnUiLangChanged()
	{
		if (_uiMarshal.InvokeRequired)
		{
			try
			{
				_uiMarshal.BeginInvoke(OnUiLangChanged);
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			ContextMenuStrip? contextMenuStrip = _tray.ContextMenuStrip;
			_tray.ContextMenuStrip = BuildTrayMenu();
			contextMenuStrip?.Dispose();
			_tray.Text = AppInfo.DisplayName;
			MainWindow main = _main;
			if (main != null && !main.IsDisposed)
			{
				_main.Text = AppInfo.DisplayName;
			}
			KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sC());
		}
		catch (Exception ex)
		{
			LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sc(), ex);
		}
	}

	private static bool StartedMinimized(string[] args)
	{
		return args.Any((string a) => string.Equals(a, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TW(), StringComparison.OrdinalIgnoreCase));
	}

	private static bool AccountLoggedIn()
	{
		return DeviceTokenStore.Load()?.Complete ?? false;
	}

	private bool SignedOutOfAccount()
	{
		return ShouldSignOut(_settingsService.Settings.AccountEverLoggedIn, AccountLoggedIn());
	}

	public static bool ShouldSignOut(bool everLoggedIn, bool loggedIn)
	{
		if (everLoggedIn)
		{
			return !loggedIn;
		}
		return false;
	}

	private void OnTrayIconActivated()
	{
		AgentSettings settings = _settingsService.Settings;
		if (!SignedOutOfAccount() && ((settings.IsPaired && !string.IsNullOrEmpty(_settingsService.GetDeviceToken())) || AccountLoggedIn()))
		{
			ShowMainWindow();
		}
		else
		{
			ShowRegistration(null);
		}
	}

	public void SignalShowUi()
	{
		try
		{
			if (_uiMarshal.IsHandleCreated)
			{
				_uiMarshal.BeginInvoke(OnTrayIconActivated);
			}
		}
		catch
		{
		}
	}

	public void SignalUninstallExit()
	{
		try
		{
			_uninstallExitRequested = true;
			LogService.Info("uninstall cleanup: shutting down ONYX");
			if (_uiMarshal.IsHandleCreated)
			{
				_uiMarshal.BeginInvoke(ExitApp);
			}
			else
			{
				LogService.Warn("uninstall cleanup: UI handle unavailable");
			}
		}
		catch (Exception ex)
		{
			LogService.Warn("uninstall cleanup: shutdown request failed: " + ex.GetType().Name + " " + ex.Message);
		}
	}

	private bool RuntimeReadyOrGate()
	{
		try
		{
			if (WebView2Runtime.Detect().State == WebView2Runtime.RuntimeState.Ok)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sD() + ex.Message);
			return true;
		}
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sd());
		if (_gate == null || _gate.IsDisposed)
		{
			_gate = new RuntimeGateForm();
			_gate.Show();
		}
		else
		{
			_gate.Show();
			_gate.WindowState = FormWindowState.Normal;
			_gate.Activate();
			_gate.BringToFront();
		}
		return false;
	}

	private MainWindow? MainForPopup()
	{
		if (AccountWindowBlocked)
		{
			ShowRegistration(null);
			return null;
		}
		try
		{
			ShowMainWindow();
		}
		catch
		{
		}
		MainWindow main = _main;
		if (main == null || main.IsDisposed)
		{
			return null;
		}
		return main;
	}

	private void HostAlert(string title, string message, string tone)
	{
		MainWindow mainWindow = MainForPopup();
		if (mainWindow != null)
		{
			mainWindow.HostAlert(title, message, tone);
		}
		else
		{
			MessageBox.Show(UiLang.TLines(message), UiLang.T(title), MessageBoxButtons.OK, (tone == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE()) ? MessageBoxIcon.Asterisk : MessageBoxIcon.Exclamation);
		}
	}

	private Task<bool> HostConfirmAsync(string title, string message, string okLabel)
	{
		MainWindow mainWindow = MainForPopup();
		if (mainWindow != null)
		{
			return mainWindow.HostConfirmAsync(title, message, okLabel, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
		}
		return Task.FromResult(MessageBox.Show(UiLang.TLines(message), UiLang.T(title), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
	}

	private void ShowMainWindow()
	{
		if (AccountWindowBlocked)
		{
			ShowRegistration(null);
		}
		else if (RuntimeReadyOrGate())
		{
			EnsureMainWindow(show: true);
		}
	}

	private void OnGameSessionChangedForWarmup(bool active)
	{
		if (!active)
		{
			return;
		}
		_gameTracker.GameSessionChanged -= OnGameSessionChangedForWarmup;
		try
		{
			if (_uiMarshal.IsHandleCreated)
			{
				_uiMarshal.BeginInvoke(WarmHiddenWindow);
			}
		}
		catch
		{
		}
	}

	private void WarmHiddenWindow()
	{
		if (AccountWindowBlocked)
		{
			return;
		}
		try
		{
			if (WebView2Runtime.Detect().State != WebView2Runtime.RuntimeState.Ok)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sF());
				return;
			}
			EnsureMainWindow(show: false);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sf());
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sG(), ex);
		}
	}

	private void EnsureMainWindow(bool show)
	{
		if (AccountWindowBlocked)
		{
			if (show)
			{
				ShowRegistration(null);
			}
		}
		else if (_main == null || _main.IsDisposed)
		{
			MainWindowCallbacks callbacks = new MainWindowCallbacks
			{
				ExitForGpuRecovery = ExitApp,
				TakeOverFanStartupHub = TakeOverFanStartupHub,
				FpsSelfTest = () => OnFpsSelfTestAsync(),
				NetworkSelfTest = () => OnNetworkSelfTestClickedAsync(),
				FpsSelfTestReport = () => _gameTracker.RunFpsSelfTestReportAsync(),
				NetworkSelfTestReport = () => _netEnforcement.SelfTestReportAsync(),
				CopyErrorReport = delegate
				{
					OnCopyErrorReport();
				},
				CheckForUpdate = (bool auto) => CheckForUpdatesAsync(auto),
				InstallUpdate = delegate
				{
					ApplyUpdateAndExit();
				},
				Notify = delegate(string text)
				{
					TrayTip(6000, text, ToolTipIcon.Info);
				},
				NetworkEmergencyRestore = () => _netEnforcement.EmergencyRestoreAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tS()),
				};
			_main = new MainWindow(_settingsService, _hardware, _startup, _healthMonitor, _api, _account, _gameTracker, _perfHistory, _gamingDiscovery, _overlay, _hwOpt, _fanCurve, callbacks, _cond, _netSampler, _energy, _winBlock, SessionUpload);
			_main.AttachDebloat(_debloat);
			if (_debloatPopupDue)
			{
				_debloatPopupDue = false;
				_main.ShowDebloatReapplyPopup(_debloatPopupKind);
			}
			_main.AccountSessionLogoutRequested += delegate
			{
				_ = LogoutAccountDeviceAsync();
			};
			_main.AccountRefreshRequested += delegate
			{
				_ = _accountSync.RetryNowAsync();
			};
			_main.Show();
			if (!show)
			{
				_main.Hide();
			}
			if (show)
			{
				KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sg());
				_ = _accountSync.KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sg());
			}
		}
		else if (show)
		{
			_main.RefreshAndLayout();
			_main.Show();
			_main.WindowState = FormWindowState.Normal;
			_main.Activate();
			_main.BringToFront();
			KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sg());
			_ = _accountSync.KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sg());
		}
	}

	private Task OnFpsSelfTestAsync()
	{
		MainWindow mainWindow = MainForPopup();
		if (mainWindow != null)
		{
			mainWindow.HostRunTest(network: false);
			return Task.CompletedTask;
		}
		GcResultDialog.ShowAsync(new ResultReport
		{
			Badge = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sH(),
			Title = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sh(),
			Rows = 
			{
				new ResultRow
				{
					Label = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sI(),
					Value = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.si()
				}
			}
		}, _gameTracker.RunFpsSelfTestReportAsync());
		return Task.CompletedTask;
	}

	private void OnCopyErrorReport(bool fromTray = false)
	{
		string recentText = LogService.GetRecentText();
		if (string.IsNullOrWhiteSpace(recentText))
		{
			HostAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sj(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sE());
			return;
		}
		try
		{
			Clipboard.SetText(recentText);
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sK(), ex);
			HostAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sJ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sk() + Environment.NewLine + LogService.LogFilePath, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
			return;
		}
		if (fromTray)
		{
			TrayTip(4000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sL(), ToolTipIcon.Info);
		}
	}

	private async Task OnNetworkSelfTestClickedAsync()
	{
		MainWindow mainWindow = MainForPopup();
		if (mainWindow != null)
		{
			mainWindow.HostRunTest(network: true);
		}
		else
		{
			GcResultDialog.Show(await _netEnforcement.SelfTestReportAsync());
		}
	}

	private void ShowRegistrationOrNotify(string notice, string trayText)
	{
		if (_startedMinimized && (_main == null || _main.IsDisposed || !_main.Visible))
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sl());
			TrayTip(9000, trayText, ToolTipIcon.Warning);
		}
		else
		{
			ShowRegistration(notice);
		}
	}

	private void ShowRegistration(string? notice)
	{
		if (!_accountDeviceLogoutBusy)
		{
			ShowMainWindow();
		}
	}

	private void KickSessionUpload(string why)
	{
		Task.Run(async delegate
		{
			_ = 1;
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(8.0)).ConfigureAwait(continueOnCapturedContext: false);
				int num = await SessionUpload.FlushAsync(force: true).ConfigureAwait(continueOnCapturedContext: false);
				if (num > 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHY());
					defaultInterpolatedStringHandler.AppendFormatted(why);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHy());
					defaultInterpolatedStringHandler.AppendFormatted(num);
					LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			catch (Exception ex)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHZ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		});
	}

	private void ResumeServicesAfterPairing()
	{
		if (!AccountWindowBlocked)
		{
			if (!_heartbeatTimer.Enabled)
			{
				_heartbeatTimer.Start();
			}
			_healthMonitor.Start();
			_gameTracker.Start();
			_powerCommands.Start();
			_gamingDiscovery.Start();
			_agentSync.Start();
			_hwOpt.Start();
			KickSessionUpload(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sM());
			_cond.Start();
			_energy.Start();
			try
			{
				StartRgb();
			}
			catch (Exception ex)
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sm(), ex);
			}
			_shWatchTimer.Start();
			HookPowerNotifications();
			ReconcileOnyxWake();
		}
	}

	private void OnPairingSucceeded(object? sender, EventArgs e)
	{
		if (!_accountDeviceLogoutBusy && !_accountDeviceCleanupPending && !(sender is Form { IsDisposed: not false }) && (!_accountDeviceSignedOut || AccountLoggedIn()))
		{
			_accountDeviceSessionGeneration++;
			_accountDeviceSignedOut = false;
			ResumeServicesAfterPairing();
			if (RuntimeStatus.AccountLoggedIn = AccountLoggedIn())
			{
				_accountSync.Start();
				_accountSync.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sN());
				_ = _accountSync.KickAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sN());
			}
			_ = SendHeartbeatAsync(isInitial: true);
			if (_main == null || _main.IsDisposed || !_main.Visible)
			{
				TrayTip(3000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sn(), ToolTipIcon.Info);
			}
		}
	}

	private void OnFormHiddenToTray(object? sender, EventArgs e)
	{
		TrayTip(2000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sO(), ToolTipIcon.Info);
	}

	private void OnPairingFlowFinished(object? sender, EventArgs e)
	{
		ShowMainWindow();
	}

	private async Task<bool> SendHeartbeatAsync(bool isInitial = false)
	{
		if (_hbBusy)
		{
			return false;
		}
		AgentSettings settings = _settingsService.Settings;
		string deviceToken = _settingsService.GetDeviceToken();
		if (!settings.IsPaired || string.IsNullOrEmpty(deviceToken) || string.IsNullOrEmpty(settings.DeviceUuid))
		{
			return false;
		}
		int sessionGeneration = _accountDeviceSessionGeneration;
		_hbBusy = true;
		_hbLastAttemptUtc = DateTime.UtcNow;
		try
		{
			HeartbeatRequest req = new HeartbeatRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), settings.DeviceUuid, deviceToken, AppInfo.Version);
			ApiResult<HeartbeatResponse> apiResult = await _api.HeartbeatAsync(req);
			if (sessionGeneration != _accountDeviceSessionGeneration || !_settingsService.Settings.IsPaired || _settingsService.Settings.DeviceUuid != req.DeviceUuid || _settingsService.GetDeviceToken() != req.DeviceToken)
			{
				return false;
			}
			if (!apiResult.TransportOk || apiResult.Data == null)
			{
				string text2 = (RuntimeStatus.TelegramLastFailureDetail = (apiResult.TransportOk ? TelegramClaimDiagnostics.Server(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPT(), null, apiResult.HttpStatusCode, UiLang.IsEn) : TelegramClaimDiagnostics.Transport(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), apiResult, UiLang.IsEn)));
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYz() + text2);
				HbFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlW() + apiResult.FailKind);
				return false;
			}
			if (apiResult.Data.Ok)
			{
				HbSucceeded();
				_settingsService.MarkTelegramContact();
				RuntimeStatus.NetworkControlAvailable = _netEnforcement.ResolvedCapability;
				if (!_settingsService.Settings.SpecsSubmitted)
				{
					_ = TrySubmitSpecsAsync();
				}
				return true;
			}
			if (string.Equals(apiResult.Data.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP(), StringComparison.OrdinalIgnoreCase))
			{
				RuntimeStatus.TelegramLastFailureDetail = TelegramClaimDiagnostics.Server(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP(), null, apiResult.HttpStatusCode, UiLang.IsEn);
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYz() + RuntimeStatus.TelegramLastFailureDetail);
				HandleRevoked(isInitial);
				return false;
			}
			RuntimeStatus.TelegramLastFailureDetail = TelegramClaimDiagnostics.Server(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xm(), apiResult.Data.Error, null, apiResult.HttpStatusCode, UiLang.IsEn);
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYz() + RuntimeStatus.TelegramLastFailureDetail);
			HbFailed(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FyA() + TelegramClaimDiagnostics.SafeCode(apiResult.Data.Error));
			return false;
		}
		finally
		{
			_hbBusy = false;
		}
	}

	private void HbFailed(string why)
	{
		_hbFailStreak++;
		RuntimeStatus.TelegramFailStreak = _hbFailStreak;
		int num = _config.HeartbeatIntervalSeconds * 1000;
		int num2 = (((_api.Breaker?.Step ?? 0) >= 3) ? _api.Breaker.IntervalHintMs(num) : (_hbFailStreak switch
		{
			1 => 15000, 
			2 => 30000, 
			3 => 60000, 
			_ => num, 
		}));
		int num3 = num2;
		int interval = JitterHb(num3);
		_heartbeatTimer.Interval = interval;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.so());
		defaultInterpolatedStringHandler.AppendFormatted(num3 / 1000);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sP());
		defaultInterpolatedStringHandler.AppendFormatted(_hbFailStreak);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oW());
		defaultInterpolatedStringHandler.AppendFormatted(why);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private void HbSucceeded()
	{
		RuntimeStatus.TelegramFailStreak = 0;
		RuntimeStatus.TelegramLastFailureDetail = string.Empty;
		if (_hbFailStreak != 0)
		{
			_hbFailStreak = 0;
			_heartbeatTimer.Interval = JitterHb(_config.HeartbeatIntervalSeconds * 1000);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sp());
		}
	}

	private void RetryConnectionsNow()
	{
		PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sQ(), delegate
		{
			_api.Breaker?.Rearm(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sb());
			_hbLastAttemptUtc = DateTime.MinValue;
			KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sb());
			_ = _accountSync.RetryNowAsync();
		});
	}

	private void PostToUi(string what, Action body)
	{
		try
		{
			if (!_uiMarshal.IsHandleCreated)
			{
				return;
			}
			_uiMarshal.BeginInvoke(delegate
			{
				try
				{
					body();
				}
				catch (Exception ex)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(20, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYB());
					defaultInterpolatedStringHandler.AppendFormatted(what);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EBG());
					defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
					defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			});
		}
		catch
		{
		}
	}

	private void KickBothLegs(string reason)
	{
		PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sq() + reason, delegate
		{
			_ = JitteredKickAsync(delegate
			{
				_api.Breaker?.Rearm(reason);
				_accountSync.Rearm(reason);
				KickHeartbeatUi(reason);
				_ = _accountSync.KickAsync(reason);
			});
		});
	}

	private void KickHeartbeatUi(string reason)
	{
		if (_exiting || _coreDisposed || !_settingsService.Settings.IsPaired)
		{
			CancelHeartbeatRecovery();
			return;
		}
		_hbRecovery.Request(reason);
		DrainHeartbeatRecovery();
	}

	private void OnLocalRouteChanged()
	{
		PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sR(), delegate
		{
			KickHeartbeatUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sR());
		});
	}

	private void CancelHeartbeatRecovery()
	{
		_hbRecovery.Cancel();
		_hbRecoveryTimer?.Stop();
	}

	private async void DrainHeartbeatRecovery()
	{
		if (_exiting || _coreDisposed || !_settingsService.Settings.IsPaired)
		{
			CancelHeartbeatRecovery();
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		int num = _hbRecovery.DelayMs(utcNow, _hbLastAttemptUtc, _hbBusy);
		if (num < 0)
		{
			return;
		}
		if (num > 0)
		{
			if (_hbRecoveryTimer == null)
			{
				_hbRecoveryTimer = new System.Windows.Forms.Timer();
				_hbRecoveryTimer.Tick += delegate
				{
					DrainHeartbeatRecovery();
				};
			}
			_hbRecoveryTimer.Interval = num;
			_hbRecoveryTimer.Start();
			return;
		}
		_hbRecoveryTimer?.Stop();
		string text = _hbRecovery.Take(utcNow, _hbLastAttemptUtc, _hbBusy);
		if (text == null)
		{
			return;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYo() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		try
		{
			await SendHeartbeatAsync();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYP() + ex.GetType().Name);
		}
	}

	private static void CacheBanners(BannerBundleDto? bundle)
	{
		try
		{
			BannerCacheService.Instance.Sync(bundle);
		}
		catch (Exception ex)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sY() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private HardwareInfo CollectHardwareShared()
	{
		lock (_hwLock)
		{
			return _hwShared ?? (_hwShared = _hardware.Collect());
		}
	}

	private SubmitSpecsRequest BuildSpecsRequest(HardwareInfo hw, string uuid, string token)
	{
		return new SubmitSpecsRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sy(), uuid, token, hw.CpuModel, hw.GpuModel, hw.WindowsVersion, AppInfo.Version, hw.MotherboardSummary, hw.BiosSummary, hw.RamSummary, hw.StorageSummary, _hardware.ToJson(hw));
	}

	private async Task TrySubmitSpecsAsync()
	{
		if (_specsBusy)
		{
			return;
		}
		AgentSettings settings = _settingsService.Settings;
		string token = _settingsService.GetDeviceToken();
		if (!settings.IsPaired || settings.SpecsSubmitted || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(settings.DeviceUuid))
		{
			return;
		}
		int sessionGeneration = _accountDeviceSessionGeneration;
		_specsBusy = true;
		try
		{
			string uuid = settings.DeviceUuid;
			HardwareInfo hw = await Task.Run((Func<HardwareInfo>)CollectHardwareShared);
			if (sessionGeneration != _accountDeviceSessionGeneration || !_settingsService.Settings.IsPaired || _settingsService.Settings.DeviceUuid != uuid || _settingsService.GetDeviceToken() != token)
			{
				return;
			}
			SubmitSpecsRequest req = BuildSpecsRequest(hw, uuid, token);
			ApiResult<SimpleResponse> apiResult = await _api.SubmitSpecsAsync(req);
			if (sessionGeneration != _accountDeviceSessionGeneration || !_settingsService.Settings.IsPaired || _settingsService.Settings.DeviceUuid != req.DeviceUuid || _settingsService.GetDeviceToken() != req.DeviceToken)
			{
				return;
			}
			if (apiResult.TransportOk)
			{
				SimpleResponse data = apiResult.Data;
				if (data != null && data.Ok)
				{
					_settingsService.SetSpecsSubmitted(submitted: true);
					_settingsService.MarkTelegramContact();
					return;
				}
			}
			if (apiResult.TransportOk)
			{
				SimpleResponse data2 = apiResult.Data;
				if (data2 != null && data2.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
				{
					HandleRevoked(isInitial: false);
				}
			}
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fya() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ex.Message);
		}
		finally
		{
			_specsBusy = false;
		}
	}

	private void HandleRevoked(bool isInitial)
	{
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sZ());
		_heartbeatTimer.Stop();
		_healthMonitor.Stop();
		_gameTracker.Stop();
		_powerCommands.Stop();
		_gamingDiscovery.Stop();
		_agentSync.Stop();
		_hwOpt.Stop();
		_ = _netEnforcement.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sz());
		_ = _winBlock.RestoreAllAsync(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sz());
		CancelHeartbeatRecovery();
		_settingsService.ClearPairing();
		ReconcileOnyxWake();
		if (!AccountLoggedIn())
		{
			_shWatchTimer.Stop();
		}
		if (AccountLoggedIn())
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TA());
			ReconcileOnyxWake();
			TrayTip(7000, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ta(), ToolTipIcon.Warning);
		}
		else
		{
			ShowRegistrationOrNotify(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TB(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tb());
		}
	}

	// GitHub update flow (see GitHubUpdates): the check runs against the
	// public releases feed; downloads stay manual (the user presses
	// "Download and Install"), only the lightweight check is automatic.
	public Task CheckForUpdatesAsync(bool auto)
	{
		return GitHubUpdates.CheckAsync(auto);
	}

	// The web "updInstall" action lands here. GitHubUpdates.PrepareHandoffAsync
	// downloads (if needed), verifies the SHA-256 and launches ONYX.Updater.exe;
	// it only returns true after the updater signalled handoff.ready, so an
	// exit at that point can never lose the running installation.
	// ------------------------------------------------ startup recovery gate

	// Runs at the very beginning of Program.Main, BEFORE any normal
	// initialization (config, services, UI). If the last update was
	// interrupted mid-apply (transaction marker present), ONYX must not start:
	// its own image files would be locked and a half-updated install could
	// crash. The app exits immediately after launching ONYX.Updater.exe in
	// recovery-only mode; the updater restores the previous version and
	// relaunches ONYX. Returns true when normal startup must NOT continue.
	public static bool RunStartupRecoveryGate()
	{
		try
		{
			if (!GitHubUpdates.PendingStartupRecovery())
			{
				return false;
			}
			string dir = AppContext.BaseDirectory;
			LogService.Info("startup recovery: interrupted update transaction detected; ONYX will not start until it is repaired (" + dir + ")");
			if (GitHubUpdates.RecoveryPreviouslyFailed())
			{
				// loop prevention: a previous recovery failed - never auto-retry
				bool en = UiLang.IsEn;
				System.Windows.Forms.DialogResult choice = System.Windows.Forms.MessageBox.Show(
					en
						? "An interrupted update could not be repaired automatically, so ONYX did not start. Nothing was deleted.\n\nResolve the problem (for example a program locking the ONYX folder, missing disk space or missing permissions) and start ONYX again.\n\nRetry the repair now?"
						: "یک به\u200cروزرسانی نیمه\u200cکاره به\u200cصورت خودکار ترمیم نشد، بنابراین اونیکس روشن نشد. هیچ چیزی حذف نشده است.\n\nابتدا مشکل را برطرف کنید (مثلاً برنامه\u200cای که پوشه اونیکس را قفل کرده، کمبود فضای دیسک یا نداشتن دسترسی) و سپس دوباره اونیکس را اجرا کنید.\n\nترمیم همین حالا انجام شود؟",
					"ONYX", System.Windows.Forms.MessageBoxButtons.YesNo, System.Windows.Forms.MessageBoxIcon.Warning);
				if (choice != System.Windows.Forms.DialogResult.Yes)
				{
					return true; // safe exit; marker and backup stay untouched
				}
				GitHubUpdates.ClearRecoveryFailFlag();
			}
			return LaunchRecoveryUpdater(dir);
		}
		catch (Exception ex)
		{
			try
			{
				LogService.Error("startup recovery gate failed", ex);
			}
			catch
			{
			}
			try
			{
				bool en2 = UiLang.IsEn;
				System.Windows.Forms.MessageBox.Show(
					en2 ? "ONYX could not check for an interrupted update. To stay safe, ONYX did not start. Start ONYX again to retry."
						: "اونیکس نتوانست وضعیت به\u200cروزرسانی نیمه\u200cکاره را بررسی کند. برای ایمنی، اونیکس روشن نشد. برای تلاش مجدد دوباره اونیکس را اجرا کنید.",
					"ONYX", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Exclamation);
			}
			catch
			{
			}
			return true;
		}
	}

	// Launches the updater in recovery-only mode and reports that normal
	// startup must not continue; the updater relaunches ONYX after success.
	private static bool LaunchRecoveryUpdater(string dir)
	{
		string exe = Path.Combine(dir, "ONYX.Updater.exe");
		if (!File.Exists(exe))
		{
			bool en = UiLang.IsEn;
			System.Windows.Forms.MessageBox.Show(
				en ? "The update helper (ONYX.Updater.exe) is missing, so an interrupted update cannot be repaired and ONYX did not start."
					: "کمک\u200cیار به\u200cروزرسانی (ONYX.Updater.exe) وجود ندارد، بنابراین به\u200cروزرسانی نیمه\u200cکاره ترمیم نمی\u200cشود و اونیکس روشن نشد.",
				"ONYX", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Exclamation);
			return true; // safe exit
		}
		string lang = UiLang.IsEn ? "en" : "fa";
		// BaseDirectory ends with a backslash; a trailing \" inside a quoted
		// Windows argument would corrupt the path - pass it without the tail
		string arg = dir.TrimEnd(Path.DirectorySeparatorChar);
		LogService.Info("startup recovery: launching ONYX.Updater.exe --recover");
		System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe)
		{
			Arguments = "--recover \"" + arg + "\" --lang " + lang,
			UseShellExecute = false
		});
		// the app must exit BEFORE the updater touches files: a running ONYX
		// locks its own assemblies, which recovery has to restore
		return true;
	}

	private async void ApplyUpdateAndExit()
	{
		bool ok = await GitHubUpdates.PrepareHandoffAsync();
		if (ok)
		{
			ExitApp();
			return;
		}
		GitHubUpdates.Snapshot snap = GitHubUpdates.Current;
		string err = snap.Error ?? "update.err.generic";
		HostAlert(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TC(), UiLang.IsEn ? UpdateErrorEn(err) : UpdateErrorFa(err), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.se());
	}

	private static string UpdateErrorEn(string key)
	{
		switch (key)
		{
			case "update.err.net":
				return "The update could not be downloaded. Check your internet connection and try again.";
			case "update.err.hash":
				return "The downloaded update failed its integrity check and was discarded. Nothing was changed - please try again.";
			case "update.err.feed":
				return "The update information failed signature verification. Nothing was changed.";
			case "update.err.generic":
			case "update.err.apply":
				return "Updating files failed. Your installation was left unchanged or restored.";
			case "update.err.permission":
				return "ONYX does not have permission to update this folder. Nothing was changed.";
			case "update.err.installer":
				return "The installer did not finish. Your previous installation was restored.";
			case "update.err.locked":
				return "A file is locked by another process. Nothing was changed.";
			case "update.err.appRunning":
				return "ONYX did not close in time, so the update was cancelled. Nothing was changed.";
			case "update.err.backup":
				return "A reliable backup could not be created. Nothing was changed.";
			case "update.err.rollback":
				return "Automatic rollback could not be completed. ONYX will repair itself at the next start.";
			case "update.err.version":
				return "The new version could not be verified after installation; the previous version was restored.";
			case "update.err.timeout":
				return "The update timed out. Nothing was changed.";
			case "update.err.busy":
				return "Another update is already in progress.";
			case "update.err.disk":
				return "There is not enough free disk space to download and install this update.";
			case "update.err.noupdater":
				return "The update helper (ONYX.Updater.exe) is missing from the installation folder.";
			case "update.err.handoff":
				return "The update helper did not confirm readiness. ONYX was left running and unchanged.";
			case "update.err.asset":
				return "The release does not contain the expected download for this installation type.";
			case "update.err.pathlong":
				return "The ONYX folder is in a location that is too deep for Windows. Move ONYX to a shorter folder path (for example directly under C:\\) and try the update again. Nothing was changed.";
			case "update.err.recover":
				return "An interrupted update was detected. The previous version could not be fully restored automatically - please check the ONYX update log (update-result.log) and try the update again.";
			default:
				return "The update could not be prepared. ONYX was left running and unchanged.";
		}
	}

	private static string UpdateErrorFa(string key)
	{
		switch (key)
		{
			case "update.err.net":
				return "به\u200cروزرسانی دریافت نشد. اتصال اینترنت را بررسی کنید و دوباره تلاش کنید.";
			case "update.err.hash":
				return "سلامت فایل به\u200cروزرسانی تأیید نشد و دانلود کنار گذاشته شد. هیچ چیزی تغییر نکرده است - لطفاً دوباره تلاش کنید.";
			case "update.err.feed":
				return "اطلاعات به\u200cروزرسانی تأیید نشد. هیچ چیز تغییر نکرد.";
			case "update.err.generic":
			case "update.err.apply":
				return "جایگزینی فایل ها ناموفق بود. نصب شما تغییری نکرده یا بازگردانده شد.";
			case "update.err.permission":
				return "اجازه به\u200cروزرسانی پوشه وجود ندارد. هیچ چیز تغییر نکرد.";
			case "update.err.installer":
				return "نصب کامل نشد. نسخه قبلی بازگردانده شد.";
			case "update.err.locked":
				return "یک فایل توسط برنامه دیگری قفل است. هیچ چیز تغییر نکرد.";
			case "update.err.appRunning":
				return "اونیکس به\u200cموقع بسته نشد؛ به\u200cروزرسانی لغو شد.";
			case "update.err.backup":
				return "نسخه پشتیبان معتبر ایجاد نشد. هیچ چیز تغییر نکرد.";
			case "update.err.rollback":
				return "بازگشت خودکار کامل نشد. اونیکس در شروع بعدی خود را تعمیر می\u200cکند.";
			case "update.err.version":
				return "نسخه جدید پس از نصب تأیید نشد؛ نسخه قبلی بازگردانده شد.";
			case "update.err.timeout":
				return "زمان به\u200cروزرسانی به\u200cپایان رسید. هیچ چیز تغییر نکرد.";
			case "update.err.busy":
				return "یک به\u200cروزرسانی در حال اجرا است.";
			case "update.err.disk":
				return "فضای کافی روی دیسک برای دریافت و نصب این به\u200cروزرسانی وجود ندارد.";
			case "update.err.noupdater":
				return "کمک\u200cیار به\u200cروزرسانی (ONYX.Updater.exe) در پوشه نصب وجود ندارد.";
			case "update.err.handoff":
				return "کمک\u200cیار به\u200cروزرسانی آمادگی را تأیید نکرد. اونیکس روشن و بدون تغییر باقی ماند.";
			case "update.err.asset":
				return "این انتشار فایل دانلودی مورد انتظار برای این نوع نصب را ندارد.";
			case "update.err.pathlong":
								return "پوشه اونیکس در مسیری قرار دارد که برای ویندوز بیش از حد عمیق است. اونیکس را به مسیر کوتاه‌تری (مثلاً مستقیماً زیر درایو C) منتقل کنید و دوباره تلاش کنید. هیچ چیزی تغییر نکرده است.";
			case "update.err.recover":
				return "یک به\u200cروزرسانی نیمه\u200cکاره شناسایی شد. بازگرداندن خودکار نسخه قبلی کامل نشد - لطفاً گزارش به\u200cروزرسانی اونیکس (update-result.log) را بررسی کنید و دوباره تلاش کنید.";
			default:
				return "به\u200cروزرسانی آماده نشد. اونیکس روشن و بدون تغییر باقی ماند.";
		}
	}

	private void OnSessionEnding(object? sender, SessionEndingEventArgs e)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		using (NetworkHelperClient.ThreadDeadline.Begin(TimeSpan.FromSeconds(4.0)))
		{
			try
			{
				Task rgbShutdown = ((!RgbCoordinator.ShouldBeginSystemShutdown(e.Reason)) ? null : _rgb?.BeginSystemShutdown(NetworkHelperClient.ThreadDeadline.Remaining ?? TimeSpan.Zero));
				BlockShutdown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TD());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Td());
				defaultInterpolatedStringHandler.AppendFormatted(e.Reason);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TE());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				RunMarkerService.NoteWindowsShutdown(AppInfo.Version);
				Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ry(), delegate
				{
					_energy.Flush();
				});
				Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Te(), delegate
				{
					_netEnforcement.ShutdownRestore();
				});
				Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rW(), delegate
				{
					_hwOpt.ShutdownRestore();
				});
				Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TF(), delegate
				{
					if (rgbShutdown == null)
					{
						_rgb?.OffForAppExit();
					}
					TimeSpan timeSpan = NetworkHelperClient.ThreadDeadline.Remaining ?? TimeSpan.Zero;
					if (rgbShutdown != null && !rgbShutdown.IsCompleted && timeSpan > TimeSpan.Zero)
					{
						rgbShutdown.Wait(timeSpan);
					}
				});
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(88, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tf());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TG());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			catch
			{
			}
			finally
			{
				UnblockShutdown();
			}
		}
	}

	private void BlockShutdown(string reason)
	{
		try
		{
			MainWindow main = _main;
			nint num;
			if (main == null || main.IsDisposed || !main.IsHandleCreated)
			{
				RegistrationForm form = _form;
				num = ((form != null && !form.IsDisposed && form.IsHandleCreated) ? _form.Handle : IntPtr.Zero);
			}
			else
			{
				num = _main.Handle;
			}
			nint num2 = num;
			if (num2 != IntPtr.Zero && ShutdownBlockReasonCreate(num2, reason))
			{
				_blockedHwnd = num2;
			}
		}
		catch
		{
		}
	}

	private void UnblockShutdown()
	{
		try
		{
			if (_blockedHwnd != IntPtr.Zero)
			{
				ShutdownBlockReasonDestroy(_blockedHwnd);
			}
		}
		catch
		{
		}
		finally
		{
			_blockedHwnd = IntPtr.Zero;
		}
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ShutdownBlockReasonCreate(nint hWnd, string pwszReason);

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ShutdownBlockReasonDestroy(nint hWnd);

	private void ResolveGpuIdentityAtStartup()
	{
		GpuInfo.StoredSignatureHint = _settingsService.Settings.GpuTuneHwSignature;
		GpuIdentityWatch.InitWarnStamp(_settingsService.Settings.GpuIdentityWarnBootSec, delegate(long bootSec)
		{
			_settingsService.Settings.GpuIdentityWarnBootSec = bootSec;
		});
		_ = GpuInfo.Primary;
		GpuInfo.Identity currentIdentity = GpuInfo.CurrentIdentity;
		switch (currentIdentity.State)
		{
		case GpuInfo.IdentityState.Known:
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tg() + currentIdentity.Signature);
			break;
		case GpuInfo.IdentityState.Pending:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TH());
			defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Why);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Th());
			defaultInterpolatedStringHandler.AppendFormatted(currentIdentity.Signature);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TI());
			defaultInterpolatedStringHandler.AppendFormatted(GpuInfo.IdentityEvidence());
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ti());
			GpuIdentityWatch.WarnOncePerBoot(defaultInterpolatedStringHandler.ToStringAndClear() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TJ());
			break;
		}
		default:
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tj() + currentIdentity.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TK() + GpuInfo.IdentityEvidence());
			break;
		}
		if (GpuIdentityWatch.StartedByRestart)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tk() + GpuIdentityWatch.PredecessorSig + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TL() + (currentIdentity.Known ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tm() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tl() + currentIdentity.Why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TM())));
		}
	}

	private void StartGpuIdentityWatchIfHeld()
	{
		AppActions.ReloadForGpuIdentity = delegate
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tT(), delegate
			{
				RestartForGpuIdentity(GpuIdentityWatch.View?.FreshSig ?? string.Empty, userAsked: true);
			});
		};
		AppActions.GpuReloadBlocker = () => GpuRestartBlocker(userAsked: true);
		if (!GpuInfo.CurrentIdentity.Held)
		{
			return;
		}
		_gpuIdWatch = new GpuIdentityWatch(_settingsService.Settings.GpuTuneHwSignature, BlockerFromWatchThread, delegate
		{
			if (!_gameTracker.IsGameActive)
			{
				MainWindow main = _main;
				if (main != null && !main.IsDisposed)
				{
					return main.IsRecordingNow;
				}
				return false;
			}
			return true;
		}, delegate(string sig)
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tt(), delegate
			{
				RestartForGpuIdentity(sig, userAsked: false);
			});
		}, () => (BootSec: _settingsService.Settings.GpuIdentityRestartBootSec, Tick: _settingsService.Settings.GpuIdentityRestartTick));
		_displayChangedH = delegate
		{
			_gpuIdWatch?.Kick();
		};
		SystemEvents.DisplaySettingsChanged += _displayChangedH;
		_gpuIdWatch.Start();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TN());
	}

	private string? GpuRestartBlocker(bool userAsked)
	{
		if (_exiting)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tn();
		}
		if (_gameTracker.IsGameActive)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TO();
		}
		if (RuntimeStatus.TuneRunning || RuntimeStatus.BenchmarkRunning || _fanCurve.Scanning)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.To();
		}
		GitHubUpdates.Phase updatePhase = GitHubUpdates.Current.Phase;
		if (updatePhase == GitHubUpdates.Phase.Downloading || updatePhase == GitHubUpdates.Phase.Verifying ||
		    updatePhase == GitHubUpdates.Phase.Ready || updatePhase == GitHubUpdates.Phase.Applying)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rh();
		}
		RegistrationForm form = _form;
		if (form == null || form.IsDisposed || !form.Visible)
		{
			RuntimeGateForm gate = _gate;
			if (gate == null || gate.IsDisposed || !gate.Visible)
			{
				if (_debloatStartupBusy)
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tp();
				}
				MainWindow main = _main;
				if (main != null && !main.IsDisposed)
				{
					string text = main.GpuRestartBusyReason(userAsked);
					if (text != null)
					{
						return text;
					}
				}
				if (!userAsked && GpuIdentityWatch.UiBusy(GpuIdentityWatch.OurWindowIsForeground(), IdleMonitor.IdleSeconds()))
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TQ();
				}
				return null;
			}
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TP();
	}

	private bool MainWindowShown()
	{
		MainWindow main = _main;
		if (main != null && !main.IsDisposed && main.Visible)
		{
			return main.WindowState != FormWindowState.Minimized;
		}
		return false;
	}

	private (string? Blocker, bool WindowVisible) BlockerFromWatchThread()
	{
		if (_exiting)
		{
			return (Blocker: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tn(), WindowVisible: false);
		}
		try
		{
			if (!_uiMarshal.IsHandleCreated)
			{
				return (Blocker: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tn(), WindowVisible: false);
			}
			TaskCompletionSource<(string?, bool)> tcs = new TaskCompletionSource<(string, bool)>(TaskCreationOptions.RunContinuationsAsynchronously);
			_uiMarshal.BeginInvoke(delegate
			{
				try
				{
					tcs.TrySetResult((GpuRestartBlocker(userAsked: false), MainWindowShown()));
				}
				catch (Exception ex2)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYb());
					defaultInterpolatedStringHandler.AppendFormatted(ex2.GetType().Name);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
					defaultInterpolatedStringHandler.AppendFormatted(ex2.Message);
					defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYC());
					LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
					tcs.TrySetResult((_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYc(), false));
				}
			});
			return tcs.Task.Wait(TimeSpan.FromSeconds(5.0)) ? tcs.Task.Result : (Blocker: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tq(), WindowVisible: false);
		}
		catch (Exception ex) when (((ex is ObjectDisposedException || ex is InvalidOperationException) ? 1 : 0) != 0)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TR() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tr());
			return (Blocker: _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tn(), WindowVisible: false);
		}
	}

	private void RestartForGpuIdentity(string freshSig, bool userAsked)
	{
		if (_exiting)
		{
			return;
		}
		string text = GpuRestartBlocker(userAsked);
		if (text != null)
		{
			_gpuIdWatch?.NoteDeferred(text);
			if (userAsked)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TS() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ts());
			}
			return;
		}
		bool flag = MainWindowShown();
		if (!userAsked && flag)
		{
			_gpuIdWatch?.NoteDeferred(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TT());
			return;
		}
		MainWindow main = _main;
		string debloatPopup = ((main == null || main.IsDisposed) ? (_debloatPopupDue ? _debloatPopupKind : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) : main.DebloatPopupPending);
		if (!StartGpuIdentitySuccessor(!flag, freshSig, debloatPopup))
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tt());
			_gpuIdWatch?.NoteSuccessorFailed();
			return;
		}
		AgentSettings settings = _settingsService.Settings;
		settings.GpuIdentityRestartBootSec = GpuIdentityWatch.BootSec();
		settings.GpuIdentityRestartTick = Environment.TickCount64;
		_settingsService.Save(durable: true);
		LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TU() + freshSig + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tu() + (userAsked ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
		ExitApp();
	}

	private static bool StartGpuIdentitySuccessor(bool minimized, string freshSig, string debloatPopup)
	{
		try
		{
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tv());
				return false;
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo(processPath)
			{
				UseShellExecute = false,
				WorkingDirectory = (Path.GetDirectoryName(processPath) ?? string.Empty)
			};
			if (minimized)
			{
				processStartInfo.ArgumentList.Add(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TW());
			}
			processStartInfo.Environment[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tw()] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rM();
			processStartInfo.Environment[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TX()] = freshSig;
			if (debloatPopup.Length > 0)
			{
				processStartInfo.Environment[_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tx()] = debloatPopup;
			}
			using Process process = Process.Start(processStartInfo);
			return process != null;
		}
		catch (Exception ex)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TY());
			defaultInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
	}

	// Fan Control must initialize at startup, not only when the UI is built:
	// after a Windows boot ONYX starts minimized to the tray (--minimized),
	// EnsureMainWindow is never called, MainWindow is never constructed, and the
	// saved fan-control engine state sat unapplied until the user opened the app
	// or the Fan Control tab. This runs in the Boot() chain next to the other
	// services, fully off the UI thread.
	private int _fanStartupState;	// 0 = not started, 1 = started (duplicate-init guard)
	private FanControlHub? _fanStartupHub;

	private bool _uninstallExitRequested;

	private bool _fanCurveRestoreOk = true;

	private void StartFanControlAtStartup()
	{
		if (Interlocked.Exchange(ref _fanStartupState, 1) != 0)
		{
			return;	// already initialized (second Boot pass / context reuse)
		}
		_ = Task.Run(async delegate
		{
			try
			{
				// readiness gates: the helper pipe must be up (NVIDIA fan control
				// and pinned writes go through it) and the health monitor must be
				// running (temperature sources), matching _hwOpt's startup gating
				NetworkHelperClient helper = new NetworkHelperClient();
				DateTime boot = DateTime.UtcNow;
				while (!(await helper.EnsureServiceRunningAsync().ConfigureAwait(continueOnCapturedContext: false))
					&& (DateTime.UtcNow - boot).TotalSeconds < 120.0)
				{
					await Task.Delay(3000).ConfigureAwait(continueOnCapturedContext: false);
				}
				// Load() reads fan-control.json; StartIfEnabled() only starts the
				// control timer when the saved engine flag is on. The first engine
				// tick performs the hardware scan and applies the saved profile.
				FanControlHub hub = new FanControlHub(_healthMonitor);
				hub.Load();
				hub.StartIfEnabled();
				lock (_fanStartupGate)
				{
					// if MainWindow already created its own hub (fast UI open), the
					// UI hub owns control; drop this one without touching state
					if (_main != null && !_main.IsDisposed && _main.OwnsFanHub)
					{
						hub.Dispose();
						_fanStartupHub = null;
					}
					else
					{
						_fanStartupHub = hub;
					}
				}
				LogService.Info("fanhub: startup init done engine=" + hub.IsEngineOn);
			}
			catch (Exception ex)
			{
				LogService.Warn("fanhub: startup init failed " + ex.GetType().Name + " " + ex.Message);
			}
		});
	}

	private readonly object _fanStartupGate = new object();

	public FanControlHub? TakeOverFanStartupHub()
	{
		lock (_fanStartupGate)
		{
			FanControlHub? h = _fanStartupHub;
			_fanStartupHub = null;
			return h;
		}
	}

	private async void ExitApp()
	{
		if (_exiting)
		{
			return;
		}
		_exiting = true;
		Stopwatch exitSw = Stopwatch.StartNew();
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYp());
		ArmExitWatchdog(25000);
		try
		{
			_tray.Visible = false;
		}
		catch
		{
		}
		bool fanControlOk = true;
		if (_form != null && !_form.IsDisposed)
		{
			_form.AllowRealClose();
			_form.Close();
		}
		if (_main != null && !_main.IsDisposed)
		{
			_main.AllowRealClose();
			fanControlOk = _main.ReleaseFanControlForExit();
			_main.Close();
		}
		if (_gate != null && !_gate.IsDisposed)
		{
			_gate.Close();
		}
		_heartbeatTimer.Stop();
		_accountSync.Stop();
		_updateTimer.Stop();
		_shWatchTimer.Stop();
		// release every program the realtime frame limiter is pacing, so no game
		// is left under a debugger when ONYX goes away
		try
		{
			ONYX.App.Services.NativeFrameLimiter.Shutdown();
		}
		catch
		{
		}
		// the startup Fan Control hub (created when the app boots minimized, before
		// any MainWindow) must release its fan writes on exit exactly like the
		// MainWindow-owned hub does in Dispose
		try
		{
			FanControlHub? fanStartupHub = _fanStartupHub;
			_fanStartupHub = null;
			if (fanStartupHub != null)
			{
				fanControlOk &= fanStartupHub.ReleaseForExit();
			}
		}
		catch (Exception ex)
		{
			fanControlOk = false;
			LogService.Warn("uninstall cleanup: startup fan hub release failed: " + ex.GetType().Name + " " + ex.Message);
		}
		try
		{
			await Task.WhenAny(_gameTracker.StopAsync(), Task.Delay(1500));
		}
		catch
		{
		}
		DisposeCoreServices(deferHwOpt: true);
		bool fanCurveOk = _fanCurveRestoreOk;
		TimeSpan value = TimeSpan.FromMilliseconds(Math.Max(0L, 25000 - exitSw.ElapsedMilliseconds - 4000));
		bool gpuOk = false;
		try
		{
			gpuOk = await _hwOpt.DisposeAsync(value);
		}
		catch (Exception ex)
		{
			gpuOk = false;
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYQ(), ex);
		}
		bool hardwareOk = fanControlOk && fanCurveOk && gpuOk;
		LogService.Info("exit cleanup: hardware=" + (hardwareOk ? "ok" : "failed") + " fanControl=" + (fanControlOk ? "ok" : "failed") + " fanCurve=" + (fanCurveOk ? "ok" : "failed") + " gpuTuning=" + (gpuOk ? "ok" : "failed"));
		if (_uninstallExitRequested)
		{
			try
			{
				string resultPath = Program.UninstallRestoreResultPath;
				Directory.CreateDirectory(Path.GetDirectoryName(resultPath));
				File.WriteAllText(resultPath, (hardwareOk ? "ok" : "failed") + " fanControl=" + (fanControlOk ? "ok" : "failed") + " fanCurve=" + (fanCurveOk ? "ok" : "failed") + " gpuTuning=" + (gpuOk ? "ok" : "failed"));
			}
			catch (Exception ex3)
			{
				LogService.Warn("uninstall cleanup: could not write restore result: " + ex3.GetType().Name + " " + ex3.Message);
			}
		}
		try
		{
			if (!GpuLiveJournal.Flush(1500))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYq());
			}
		}
		catch (Exception ex2)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYR() + ex2.GetType().Name);
		}
		_uiMarshal.Dispose();
		try
		{
			GpuTuneService.MarkProfileCleared(_settingsService);
			GpuTuneService.NoteHealthySession(_settingsService);
		}
		catch
		{
		}
		RunMarkerService.Disarm();
		// nothing ONYX-owned may outlive the app: take the Telegram relay and the
		// helper service down with it (hard kills are covered by the kill-on-close
		// job and by the helpers' own app-liveness watchdogs)
		OnyxBgProcesses.ShutdownAll(stopHelper: !_uninstallExitRequested);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYr());
		defaultInterpolatedStringHandler.AppendFormatted(exitSw.ElapsedMilliseconds);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		ExitThread();
	}

	private void DisposeCoreServices(bool deferHwOpt = false)
	{
		if (_coreDisposed)
		{
			return;
		}
		_coreDisposed = true;
		_api.LocalRouteChanged -= OnLocalRouteChanged;
		CancelHeartbeatRecovery();
		_hbRecoveryTimer?.Dispose();
		_hbRecoveryTimer = null;
		try
		{
			SystemEvents.PowerModeChanged -= OnPowerModeChanged;
		}
		catch
		{
		}
		try
		{
			if (_autoResume != null)
			{
				_autoResume.AutomaticResume -= OnAutomaticResume;
				_autoResume.Dispose();
				_autoResume = null;
			}
		}
		catch
		{
		}
		try
		{
			SystemEvents.SessionEnding -= OnSessionEnding;
		}
		catch
		{
		}
		try
		{
			_rgbSessionWindow?.Dispose();
			_rgbSessionWindow = null;
		}
		catch
		{
		}
		try
		{
			if (_netAvailH != null)
			{
				NetworkChange.NetworkAvailabilityChanged -= _netAvailH;
			}
		}
		catch
		{
		}
		try
		{
			if (_netAddrH != null)
			{
				NetworkChange.NetworkAddressChanged -= _netAddrH;
			}
		}
		catch
		{
		}
		if (_displayChangedH != null)
		{
			SystemEvents.DisplaySettingsChanged -= _displayChangedH;
		}
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ty(), delegate
		{
			_gpuIdWatch?.Dispose();
		});
		AppActions.ReloadForGpuIdentity = null;
		AppActions.GpuReloadBlocker = null;
		_heartbeatTimer.Dispose();
		_updateTimer.Dispose();
		_shWatchTimer.Dispose();
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.TZ(), _accountSync.Dispose);
		AppActions.RetryConnections = null;
		AppActions.TelegramPaired = null;
		AppActions.OpenLogin = null;
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Tz(), delegate
		{
			_fanCurveRestoreOk = false;
			_fanCurveRestoreOk = _fanCurve.StopForExit();
		});
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tA(), delegate
		{
			_lcdSys?.Dispose();
		});
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ta(), delegate
		{
			_tlLcd?.Dispose();
		});
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rZ(), delegate
		{
			_rgb?.OffForAppExit();
			_rgb?.Dispose();
		});
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tB(), _energy.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rt(), _healthMonitor.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ru(), _powerCommands.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rv(), _agentSync.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rV(), _gamingDiscovery.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(), _overlay.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Te(), _netEnforcement.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tC(), _winBlock.Dispose);
		if (!deferHwOpt)
		{
			Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rW(), _hwOpt.Dispose);
		}
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rU(), _gameTracker.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tc(), _cond.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tD(), _netSampler.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.td(), _tray.Dispose);
		Step(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tE(), delegate
		{
			if (!GpuLiveJournal.Flush(1500))
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYa());
			}
		});
	}

	private void StartRgb()
	{
		if (_rgb != null)
		{
			return;
		}
		if (RgbLog.Sink == null)
		{
			RgbLog.Sink = new RgbAppLogSink();
		}
		RgbAmdHost amd = new RgbAmdHost(new RgbAmdHost.Options
		{
			BackendFactory = () => new AdlI2cBackend(new AdlNativeApi()),
			Eligible = () => GpuInfo.HasAmd && Environment.Is64BitProcess && !RgbNoAdlMarker(),
			GpuBusy = RgbGpuBusy,
			FanCommandActive = () => _fanCurve.FanCommandWithin(500)
		});
		RgbCoordinator rgbCoordinator = new RgbCoordinator(new RgbCoordinator.Options
		{
			Settings = () => _settingsService.Settings,
			Save = delegate
			{
				_settingsService.Save();
			},
			Link = new NetworkHelperRgbLink(),
			EnsureHelper = () => new NetworkHelperClient().EnsureServiceRunningAsync(),
			GpuBusy = RgbGpuBusy,
			Amd = amd
		});
		rgbCoordinator.StateChanged += delegate
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rZ(), delegate
			{
				MainWindow main4 = _main;
				if (main4 != null && !main4.IsDisposed)
				{
					main4.OnRgbStateChanged();
				}
			});
		};
		rgbCoordinator.AudioLevels += delegate(RgbAudio a)
		{
			PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYD(), delegate
			{
				MainWindow main3 = _main;
				if (main3 != null && !main3.IsDisposed)
				{
					main3.PushRgbAudio(a);
				}
			});
		};
		_rgb = rgbCoordinator;
		rgbCoordinator.PublishAsShared();
		_gameTracker.GameSessionChanged += delegate(bool inGame)
		{
			_rgb?.OnGameSessionChanged(inGame);
		};
		rgbCoordinator.Start();
		HealthMonitorService h = _healthMonitor;
		NetworkHelperClient lcdClient = new NetworkHelperClient();
		_lcdSys = new RgbLcdSysFeeder(new RgbLcdSysFeeder.Options
		{
			Settings = () => _settingsService.Settings,
			Allowed = () => true,
			Sensors = () => new LcdSensors(h.LastCpuTempC, h.LastCpuLoadPct, h.LastCpuClockMhz, h.LastCpuPowerW, h.LastGpuTempC, h.LastGpuHotspotC, h.LastGpuLoadPct, h.LastGpuClockMhz, h.LastGpuPowerW, h.LastGpuFanRpm, h.LastRamUsedGb, h.RamTotalGb),
			Send = (RgbLcdRequestDto req) => lcdClient.RgbLcdAsync(req),
			Store = LcdStreamStore.Default,
			Bridge = new RgbLcdBridge((RgbLcdRequestDto req) => lcdClient.RgbLcdAsync(req), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.te()), delegate
			{
				PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYd(), delegate
				{
					MainWindow main2 = _main;
					if (main2 != null && !main2.IsDisposed)
					{
						main2.OnRgbStateChanged();
					}
				});
			}, LcdStreamStore.Default)
		});
		_lcdSys.Start();
		_tlLcd = new TlLcdBridge(new TlLcdBridge.Options
		{
			Directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ta()),
			Allowed = () => true,
			Sensors = () => new LcdSensors(h.LastCpuTempC, h.LastCpuLoadPct, h.LastCpuClockMhz, h.LastCpuPowerW, h.LastGpuTempC, h.LastGpuHotspotC, h.LastGpuLoadPct, h.LastGpuClockMhz, h.LastGpuPowerW, h.LastGpuFanRpm, h.LastRamUsedGb, h.RamTotalGb),
			Send = (TlLcdRequestDto req) => lcdClient.RgbTlLcdAsync(req),
			Changed = delegate
			{
				PostToUi(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYE(), delegate
				{
					MainWindow main = _main;
					if (main != null && !main.IsDisposed)
					{
						main.OnRgbStateChanged();
					}
				});
			}
		});
		_tlLcd.Start();
	}

	private bool RgbGpuBusy()
	{
		if (!RuntimeStatus.TuneRunning)
		{
			MainWindow main = _main;
			if (main != null && !main.IsDisposed)
			{
				return main.RgbGpuBusy;
			}
			return false;
		}
		return true;
	}

	private static bool RgbNoAdlMarker()
	{
		try
		{
			return File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), InstallationIdentity.Current.FolderName, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tF()));
		}
		catch
		{
			return true;
		}
	}

	private static void Boot(string name, Action start)
	{
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tf() + name);
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			start();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tG() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tg(), ex);
		}
		finally
		{
			stopwatch.Stop();
			RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tH());
		}
		if (stopwatch.ElapsedMilliseconds >= 50)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tG());
			defaultInterpolatedStringHandler.AppendFormatted(name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.th());
			defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static void Step(string name, Action dispose)
	{
		RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tI() + name);
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			dispose();
		}
		catch (Exception ex)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ti() + name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tg(), ex);
		}
		finally
		{
			stopwatch.Stop();
			RunMarkerService.SetPhase(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.So());
		}
		if (stopwatch.ElapsedMilliseconds >= 500)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ti());
			defaultInterpolatedStringHandler.AppendFormatted(name);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.th());
			defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fw());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static void ArmExitWatchdog(int timeoutMs)
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			Thread.Sleep(timeoutMs);
			try
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYe());
				defaultInterpolatedStringHandler.AppendFormatted(timeoutMs);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYF());
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			catch
			{
			}
			Thread thread2 = new Thread((ThreadStart)delegate
			{
				Thread.Sleep(2000);
				try
				{
					Process.GetCurrentProcess().Kill();
				}
				catch
				{
				}
			});
			thread2.IsBackground = true;
			thread2.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FYf();
			thread2.Start();
			OnyxBgProcesses.ShutdownAll();
			Environment.Exit(0);
		});
		thread.IsBackground = true;
		thread.Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tJ();
		thread.Start();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			DisposeCoreServices();
			_main?.Dispose();
		}
		base.Dispose(disposing);
	}

	private void ReconcileOnyxWake()
	{
		if (_shWakeEntitlements == null)
		{
			_shWakeEntitlements = new OnyxWakeEntitlements(delegate
			{
				AgentSettings settings = _settingsService.Settings;
				return new OnyxWakeSnapshot(settings.WakeSchedules.Select((WakeSchedule p) => new OnyxWakePlan(p.Id, p.Time, p.Days, p.Enabled)).ToArray(), settings.WakeTestAtUtc.HasValue);
			}, new OnyxWakeBoundary());
		}
		_ = _shWakeEntitlements.ReconcileAsync();
	}
}
