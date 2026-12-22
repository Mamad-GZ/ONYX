using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using ONYX.App.Models;
using ONYX.App.Services.Lighting.AuraDram;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbCoordinator : IRgbSceneSink, IDisposable
{
	public sealed class Options
	{
		public Func<AgentSettings> Settings { get; init; } = () => new AgentSettings();


		public Action Save { get; init; } = delegate
		{
		};


		public IRgbHelperLink Link { get; init; }

	
		public Func<bool> GpuBusy { get; init; } = () => false;


		public RgbAmdHost? Amd { get; init; }

		internal AuraDramHost? Aura { get; init; }

		public Func<IRgbWindowCloser>? WindowCloser { get; init; }

		// asked to bring the helper service up again when the pipe turns out to
		// be dead (RGB tab "Can't reach the ONYX service"); fire-and-forget
		public Func<Task>? EnsureHelper { get; init; }

		public IRgbClock Clock { get; init; } = SystemRgbClock.Instance;


		public bool Manual { get; init; }
	}

	private readonly AuraDramHost? _aura;

	public const int ApplyMinGapMs = 50;

	public const int SaveDebounceMs = 1000;

	public const int ScanPollMs = 1000;

	public const int DownRetryMs = 15000;

	public const int DownRetryMaxMs = 300000;

	public const int OldRetryMs = 60000;

	public const int AmdUserGapMs = 250;

	public const int ConsentMaxTries = 3;

	internal const string ErrRgbUnavailable = "rgb_unavailable";

	public static readonly TimeSpan LeaseRefresh = TimeSpan.FromDays(1.0);

	private readonly Options _o;

	private readonly object _sync = new object();

	private readonly AutoResetEvent _kick = new AutoResetEvent(initialState: false);

	private readonly RgbConflictCloser _closer;

	private readonly RgbMusicMeter? _music;

	private static readonly RgbGroup[] Groups = new RgbGroup[4]
	{
		RgbGroup.Mb,
		RgbGroup.Argb,
		RgbGroup.Ram,
		RgbGroup.Gpu
	};

	private Thread? _thread;

	private volatile bool _stop;

	private long _webRev;

	private bool _userDirty;

	private bool _autoDirty;

	private long _seq;

	private string? _lastSentFp;

	private long _lastSentUntil;

	private DateTime _lastSentUtc = DateTime.MinValue;

	private long _lastSendMs = -4611686018427387904L;

	// acknowledgment of the last completed rgb_apply: set only when the helper
	// replied Reached+Ok; _applyAckOn records whether the acknowledged scene was
	// the ON scene, so an exit waiter can require an ack of the OFF scene itself
	// (a pre-exit in-flight ON apply that lands late must not satisfy it)
	private long _applyAckAtMs;

	private bool _applyAckOn;

	private long _applyRetryAtMs;

	private string _helper = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();

	private bool _contacted;

	private int _downStreak;

	private bool _mismatchPushed;

	private RgbStatusDto? _status;

	private bool _inGame;

	private bool _gameEdge;

	private bool _tabVisible;

	private bool _tabEverShown;

	private bool _rescanWanted;

	private bool _firstViewRescanDone;

	private bool _recoveryWanted;

	private bool _recoveryInFlight;

	private string? _recoveryIssue;

	private long _lastRescanMs = -4611686018427387904L;

	private bool? _ramConsentPending;

	private string? _ramRoutePending;

	private string? _ramRouteIssue;

	private bool _ramRouteSent;

	private bool _ramRouteSwitching;

	private long _ramRouteUntil;

	private bool _ramConsentUserConfirmed;

	private long _consentRetryAtMs;

	private int _consentTries;

	private bool? _blockPending;

	private long _blockRetryAtMs;

	private int _blockTries;

	private bool _blockUnsupported;

	private bool _amdUserWanted;

	private long _lastAmdUserMs = -4611686018427387904L;

	private long _lastLeaseMs = -4611686018427387904L;

	private long _lastLeaseSentMs = -4611686018427387904L;

	private long _saveDueMs;

	private string? _stateFp;

	private bool _started;

	private int _cameBackCloseId;

	private volatile bool _systemShuttingDown;

	private bool _lifecycleReadySent;

	private bool _lifecycleUnsupported;

	private bool _cancelShutdownPending;

	private bool _amdStartupPending;

	private long _startupAtMs;

	private long _lifecycleRetryAtMs;

	private Task? _shutdownTask;

	private readonly SemaphoreSlim _shutdownCommandGate = new SemaphoreSlim(1, 1);

	private long _shutdownGeneration;

	private long _cancelGeneration;

	private TaskCompletionSource? _shutdownCancelled;

	private bool _usbRecoveryWanted;

	private bool _usbRecoveryInFlight;

	private bool _usbRecoveryWatching;

	private long _usbRecoveryBaseline;

	private long _usbRecoveryEpoch;

	private string? _usbRecoveryIssue;

	public static RgbCoordinator? Shared { get; private set; }

	public RgbScene Scene => RgbSceneBuilder.SceneOf(_o.Settings().Rgb);

	public long WebRev
	{
		get
		{
			lock (_sync)
			{
				return _webRev;
			}
		}
	}

	private static int LeaseRenew => 5000;

	public event Action<RgbAudio>? AudioLevels;

	public event Action? StateChanged;

	internal static bool ShouldBeginSystemShutdown(SessionEndReasons reason)
	{
		return reason == SessionEndReasons.SystemShutdown;
	}

	internal static void HandleSessionEndMessage(int message, nint ending, Action cancelled)
	{
		if (message == 22 && ending == 0)
		{
			cancelled();
		}
	}

	public RgbCoordinator(Options options)
	{
		_o = options ?? throw new ArgumentNullException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWM());
		if (_o.Link == null)
		{
			throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWM());
		}
		_aura = SelectAuraTestHost(options.Manual, options.Aura);
		if (_aura != null)
		{
			_aura.Changed += delegate
			{
				_kick.Set();
			};
		}
		_closer = new RgbConflictCloser(_o.WindowCloser ?? ((Func<IRgbWindowCloser>)(() => new RgbWindowCloserWin32())), (int id) => _o.Link.ConflictCloseAsync(id), RequestRescan, null, delegate(int id, bool cameBack)
		{
			lock (_sync)
			{
				_cameBackCloseId = (cameBack ? id : 0);
			}
			_kick.Set();
		}, () => _o.Link.StatusAsync(null));
		RgbAmdHost amd = _o.Amd;
		if (amd != null)
		{
			amd.Changed += delegate
			{
				_kick.Set();
			};
		}
		if (!_o.Manual)
		{
			_music = new RgbMusicMeter(delegate(RgbAudio a)
			{
				_o.Amd?.SetAudio(a);
				_aura?.SetAudio(a);
				this.AudioLevels?.Invoke(a);
			});
		}
	}

	internal static bool UsesMusic(RgbScene s)
	{
		if (s.On)
		{
			if (!Groups.Any((RgbGroup g) => s.GroupOn(g) && s.LookFor(g).Fx == FreeFx.Music))
			{
				RgbCustomFx i = s.MineBy(s.PremActive);
				if (i != null && i.Def.Motion == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.HV())
				{
					return Groups.Any((RgbGroup g) => s.GroupOn(g) && i.On(g));
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void SyncMusic(bool pausedInGame)
	{
		if (_music == null)
		{
			return;
		}
		try
		{
			_music.SetActive(!pausedInGame && UsesMusic(Scene));
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQY() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQy() + ex.GetType().Name);
		}
	}

	public void PublishAsShared()
	{
		Shared = this;
	}

	public void NoteWebRev(long webRev)
	{
		lock (_sync)
		{
			if (webRev > _webRev)
			{
				_webRev = webRev;
			}
		}
	}

	public void Commit(RgbScene next, long webRev)
	{
		RgbSettings rgbSettings = RgbOf(_o.Settings());
		bool systemPower = Scene.SystemPower;
		rgbSettings.Scene = RgbSceneBuilder.ForSettings(next);
		if (next.SystemPower && !systemPower)
		{
			lock (_sync)
			{
				_lifecycleReadySent = false;
				_startupAtMs = _o.Clock.NowMs;
				_lifecycleRetryAtMs = 0L;
			}
		}
		rgbSettings.Configured = true;
		lock (_sync)
		{
			if (webRev > _webRev)
			{
				_webRev = webRev;
			}
			_userDirty = true;
			_saveDueMs = _o.Clock.NowMs + 1000;
			if (_o.Amd != null)
			{
				_amdUserWanted = true;
			}
		}
		FeedAmd(next);
		_kick.Set();
	}

	public void Start()
	{
		bool configured = RgbOf(_o.Settings()).Configured;
		lock (_sync)
		{
			if (_started)
			{
				return;
			}
			_started = true;
			if (configured)
			{
				_autoDirty = true;
			}
		}
		RgbScene scene = Scene;
		if (configured && scene.SystemPower)
		{
			lock (_sync)
			{
				_startupAtMs = _o.Clock.NowMs;
				_amdStartupPending = _o.Amd != null;
			}
			_o.Amd?.WaitForSystemStartup();
			_aura?.WaitForSystemStartup();
		}
		FeedAmd(scene);
		if (configured)
		{
			RgbAmdHost amd = _o.Amd;
			if (amd != null)
			{
				amd.Detect();
				if (!scene.SystemPower)
				{
					amd.RequestWrite(RgbAmdWriteReason.AppStart);
				}
			}
		}
		if (!_o.Manual)
		{
			Thread obj = new Thread(Loop)
			{
				IsBackground = true,
				Priority = ThreadPriority.BelowNormal,
				Name = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQZ()
			};
			Thread thread = obj;
			_thread = obj;
			thread.Start();
		}
		_kick.Set();
	}

	public void OnTabShown(bool visible)
	{
		bool flag = false;
		lock (_sync)
		{
			if (_tabVisible == visible)
			{
				return;
			}
			_tabVisible = visible;
			if (visible)
			{
				_lastLeaseMs = -4611686018427387904L;
				flag = !_tabEverShown;
				_tabEverShown = true;
			}
		}
		if (flag)
		{
			_o.Amd?.Detect();
		}
		_kick.Set();
	}

	public void OnGameSessionChanged(bool inGame)
	{
		lock (_sync)
		{
			if (_inGame == inGame && !_gameEdge)
			{
				return;
			}
			_inGame = inGame;
			_gameEdge = true;
		}
		FeedAmd(Scene);
		if (!inGame && PauseInGame())
		{
			_o.Amd?.Pulse();
		}
		_kick.Set();
	}

	public void OnResume()
	{
		lock (_sync)
		{
			if (RgbOf(_o.Settings()).Configured)
			{
				_autoDirty = true;
			}
			_lastLeaseMs = -4611686018427387904L;
		}
		_o.Amd?.OnResume();
		_aura?.OnResume();
		_kick.Set();
	}

	public void OnOnyxChanged()
	{
		bool configured = RgbOf(_o.Settings()).Configured;
		lock (_sync)
		{
			if (configured)
			{
				_autoDirty = true;
			}
		}
		FeedAmd(Scene);
		if (configured)
		{
			_o.Amd?.RequestWrite(RgbAmdWriteReason.Permission);
		}
		_kick.Set();
	}

	public void RequestRescan()
	{
		lock (_sync)
		{
			_rescanWanted = true;
		}
		_o.Amd?.Rescan();
		_aura?.Rescan();
		_kick.Set();
	}

	public void RequestRecovery()
	{
		lock (_sync)
		{
			if (_stop || _systemShuttingDown || _recoveryInFlight || _helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				return;
			}
			RgbStatusDto status = _status;
			if (status == null || !(status.OffReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDT()) || !status.RecoveryAvailable)
			{
				return;
			}
			_recoveryWanted = (_recoveryInFlight = true);
			_recoveryIssue = null;
			_firstViewRescanDone = true;
			_rescanWanted = false;
		}
		_kick.Set();
	}

	private void CancelQueuedRecovery(string? issue)
	{
		if (_recoveryWanted)
		{
			_recoveryWanted = (_recoveryInFlight = false);
			_recoveryIssue = issue;
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GQz() + (issue ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqA());
		}
	}

	public void SetPauseInGame(bool on)
	{
		RgbOf(_o.Settings()).PauseInGame = on;
		lock (_sync)
		{
			_gameEdge = true;
			_saveDueMs = _o.Clock.NowMs + 1000;
		}
		FeedAmd(Scene);
		if (!on)
		{
			_o.Amd?.Pulse();
		}
		_kick.Set();
	}

	private bool PauseInGame()
	{
		return RgbOf(_o.Settings()).PauseInGame;
	}

	public void SetOffOnExit(bool on)
	{
		RgbOf(_o.Settings()).OffOnExit = on;
		lock (_sync)
		{
			_saveDueMs = _o.Clock.NowMs + 500;
		}
		_kick.Set();
	}

	public void OffForAppExit()
	{
		try
		{
			RgbSettings rgbSettings = RgbOf(_o.Settings());
			// the lights-off-on-exit toggle is gone from the RGB settings UI: this
			// behavior is always on, so nothing stays lit after the app (or the
			// the uninstaller closes it
			if (!rgbSettings.Configured)
			{
				return;
			}
			RgbScene scene = Scene;
			if (!scene.On)
			{
				return;
			}
			long num;
			lock (_sync)
			{
				rgbSettings.Scene = RgbSceneBuilder.ForSettings(scene.WithOn(false));
				_userDirty = true;
				_saveDueMs = _o.Clock.NowMs;
				num = _o.Clock.NowMs;
			}
			_kick.Set();
			// wait for a REAL acknowledgment instead of a fixed sleep: the helper must
			// have replied Reached+Ok to an apply of the OFF scene (any in-flight ON
			// apply that completes after arming does not count - _applyAckOn gates it).
			// The service is stopped right after this returns, and the engine discards
			// pending work at stop, so an unacknowledged off apply means the lights
			// stay lit. Bounded window; bail out early only when the helper pipe is
			// provably down (two straight misses), where no ack can ever arrive.
			long deadline = num + 5000;
			bool acked = false;
			while (!_stop)
			{
				bool down;
				lock (_sync)
				{
					acked = _applyAckAtMs >= num && !_applyAckOn;
					down = _helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp() && _downStreak >= 2;
				}
				if (acked || down)
				{
					break;
				}
				if (_o.Clock.NowMs >= deadline)
				{
					RgbLog.Info("exit: rgb off apply not acknowledged in time; continuing shutdown (helper state=" + _helper + ")");
					break;
				}
				Thread.Sleep(50);
			}
		}
		catch
		{
		}
	}

	public bool SetSapphireSource(string? source)
	{
		if (!(source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg()) && !(source == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()))
		{
			return false;
		}
		RgbSettings rgbSettings = RgbOf(_o.Settings());
		rgbSettings.SapphireSource = source;
		rgbSettings.SapphireSourceSelected = true;
		rgbSettings.Configured = true;
		lock (_sync)
		{
			_saveDueMs = _o.Clock.NowMs + 1000;
			if (_o.Amd != null)
			{
				_amdUserWanted = true;
			}
		}
		FeedAmd(Scene);
		_kick.Set();
		return true;
	}

	public void SetConflictBlock(bool on)
	{
		RgbOf(_o.Settings()).ConflictBlock = on;
		lock (_sync)
		{
			_blockPending = on;
			_blockTries = 0;
			_blockRetryAtMs = 0L;
			_blockUnsupported = false;
			_saveDueMs = _o.Clock.NowMs + 1000;
		}
		_kick.Set();
	}

	public void SetRamRoute(string? route)
	{
		if (_aura == null || !RgbRamRoute.Valid(route))
		{
			return;
		}
		lock (_sync)
		{
			RgbStatusDto status = _status;
			if (status == null)
			{
				return;
			}
			RgbRamDto? ram = status.Ram;
			if (ram == null || !ram.AuraAvailable || (_ramRouteSwitching && _ramRoutePending != null))
			{
				return;
			}
			if (route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() && !_status.Ram.AuraScope.HasValue)
			{
				_ramRouteIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO();
				return;
			}
			if (route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA())
			{
				RgbAmdHost amd = _o.Amd;
				if (amd != null && amd.OtherAsusDomain)
				{
					_ramRouteIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext();
					return;
				}
			}
			if (!_ramRouteSwitching && _ramRouteIssue == null && _status.Ram.Route == route && _status.Ram.RouteReady)
			{
				return;
			}
			_ramRoutePending = route;
			_ramRouteSwitching = true;
			_ramRouteSent = false;
			_ramRouteIssue = null;
			_ramRouteUntil = _o.Clock.NowMs + 60000;
		}
		FeedAmd(Scene);
		_kick.Set();
	}

	private void StepRamRoute()
	{
		string target;
		bool ramRouteSent;
		lock (_sync)
		{
			target = _ramRoutePending;
			ramRouteSent = _ramRouteSent;
		}
		if (target == null)
		{
			return;
		}
		if (!ramRouteSent)
		{
			AuraDramHost aura = _aura;
			if (aura != null && !aura.CloseForRouteChange())
			{
				lock (_sync)
				{
					_ramRoutePending = null;
					_ramRouteIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLo();
					return;
				}
			}
			NetworkHelperClient.RgbReply rgbReply = Call(() => _o.Link.RamRouteAsync(target == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA()));
			lock (_sync)
			{
				if (!rgbReply.Ok)
				{
					_ramRoutePending = null;
					if (rgbReply.Reached && rgbReply.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLl())
					{
						_ramRouteSwitching = false;
						_ramRouteIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext();
					}
					else
					{
						_ramRouteIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLn();
					}
				}
				else
				{
					_ramRouteSent = true;
				}
			}
			if (!rgbReply.Ok)
			{
				if (!_ramRouteSwitching)
				{
					_aura?.ResumeRoute();
				}
				FeedAmd(Scene);
				return;
			}
		}
		lock (_sync)
		{
			RgbRamDto rgbRamDto = _status?.Ram;
			if (rgbRamDto != null && rgbRamDto.RouteReady && rgbRamDto.Route == target)
			{
				_ramRoutePending = null;
				_ramRouteSwitching = false;
				_ramRouteIssue = null;
			}
			else if (_o.Clock.NowMs >= _ramRouteUntil)
			{
				_ramRoutePending = null;
				_ramRouteIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fLn();
			}
		}
		if (!_ramRouteSwitching)
		{
			_aura?.ResumeRoute();
			FeedAura(Scene);
		}
	}

	public void SetRamConsent(bool on, string? confirmedRoute = null)
	{
		lock (_sync)
		{
			if (on && confirmedRoute != null && _status?.Ram?.Route != confirmedRoute)
			{
				return;
			}
			RgbSettings rgbSettings = RgbOf(_o.Settings());
			rgbSettings.RamConsent = on;
			if (!on)
			{
				rgbSettings.AuraLightingConsent = false;
			}
			else if (_status?.Ram?.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA())
			{
				rgbSettings.AuraLightingConsent = true;
			}
			_ramConsentPending = on;
			_ramConsentUserConfirmed = on;
			_consentTries = 0;
			_consentRetryAtMs = 0L;
			_saveDueMs = _o.Clock.NowMs + 1000;
		}
		FeedAura(Scene);
		_kick.Set();
	}

	public bool CloseConflict(int closeId)
	{
		lock (_sync)
		{
			if (closeId == 1 && _status?.Ram?.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() && RgbOf(_o.Settings()).RamConsent)
			{
				return false;
			}
		}
		lock (_sync)
		{
			_cameBackCloseId = 0;
		}
		return _closer.Start(closeId);
	}

	public RgbWebStateDto BuildWebState()
	{
		RgbSettings rgbSettings = RgbOf(_o.Settings());
		RgbWebInputs rgbWebInputs;
		lock (_sync)
		{
			rgbWebInputs = new RgbWebInputs(RgbSceneBuilder.SceneOf(rgbSettings), _webRev, _helper, _status, _o.Amd?.Views ?? Array.Empty<RgbAmdDeviceView>(), _o.Amd?.Scanning ?? false, _o.Amd?.Scanned ?? true, _inGame && rgbSettings.PauseInGame, EffectiveRamConsent(rgbSettings, _status?.Ram), rgbSettings.LastSub, !_contacted && _tabVisible, _cameBackCloseId, rgbSettings.ConflictBlock, _blockUnsupported, rgbSettings.PauseInGame, rgbSettings.SapphireIntent, rgbSettings.OffOnExit);
		}
		RgbWebStateDto rgbWebStateDto = RgbWebState.Build(rgbWebInputs);
		lock (_sync)
		{
			rgbWebStateDto.RecoveryIssue = (_recoveryInFlight ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY() : _recoveryIssue);
		}
		UsbRecoveryWebState(rgbWebStateDto);
		if (_aura == null)
		{
			rgbWebStateDto.Ram.Route = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jz();
			rgbWebStateDto.Ram.AuraAvailable = false;
			rgbWebStateDto.Ram.RouteBusy = false;
			rgbWebStateDto.Ram.RouteIssue = null;
			return rgbWebStateDto;
		}
		lock (_sync)
		{
			rgbWebStateDto.Ram.RouteBusy |= _ramRouteSwitching;
			RgbWebRamDto ram = rgbWebStateDto.Ram;
			object obj = _ramRouteIssue;
			if (obj == null)
			{
				obj = _status?.Ram?.RouteIssue;
				if (obj == null)
				{
					obj = ((_status?.Ram?.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() && !_status.Ram.AuraScope.HasValue) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO() : null);
					if (obj == null)
					{
						if (_status?.Ram?.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA())
						{
							RgbAmdHost amd = _o.Amd;
							if (amd != null && amd.OtherAsusDomain)
							{
								obj = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ext();
								goto IL_028e;
							}
						}
						obj = null;
					}
				}
			}
			goto IL_028e;
			IL_028e:
			ram.RouteIssue = (string)obj;
		}
		_aura?.Decorate(rgbWebStateDto, rgbWebInputs.Status);
		return rgbWebStateDto;
	}

	public Task BeginSystemShutdown(TimeSpan budget)
	{
		lock (_sync)
		{
			if (_systemShuttingDown)
			{
				return _shutdownTask ?? Task.CompletedTask;
			}
			if (_stop || !RgbOf(_o.Settings()).Configured || !Scene.SystemPower)
			{
				return Task.CompletedTask;
			}
			_systemShuttingDown = true;
			CancelQueuedRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nt());
			_cancelShutdownPending = false;
			long generation = ++_shutdownGeneration;
			TaskCompletionSource taskCompletionSource = (_shutdownCancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously));
			_amdUserWanted = false;
			DateTime dateTime = DateTime.UtcNow.Add((budget < TimeSpan.Zero) ? TimeSpan.Zero : budget);
			RgbLeaseDto lease = Lease(_inGame && PauseInGame());
			Task amd = Task.WhenAll(_o.Amd?.BeginSystemShutdown(dateTime) ?? Task.CompletedTask, _aura?.BeginSystemShutdown(dateTime) ?? Task.CompletedTask);
			_shutdownTask = ShutdownAsync(dateTime, lease, amd, generation, taskCompletionSource.Task);
			_kick.Set();
			return _shutdownTask;
		}
	}

	private async Task ShutdownAsync(DateTime deadline, RgbLeaseDto lease, Task amd, long generation, Task cancelled)
	{
		_ = 4;
		try
		{
			TimeSpan timeSpan = deadline - DateTime.UtcNow;
			if (timeSpan <= TimeSpan.Zero)
			{
				return;
			}
			NetworkHelperClient.RgbReply r = await OrderedLifecycleAsync(2, generation, deadline, lease).ConfigureAwait(continueOnCapturedContext: false);
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJR() + r.Reached + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cqh() + r.Ok);
			while (r.Ok && _systemShuttingDown && generation == Interlocked.Read(ref _shutdownGeneration))
			{
				RgbStatusDto status = r.Status;
				if (status != null)
				{
					lock (_sync)
					{
						_status = status;
					}
					if (status.Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && status.LifecycleDone)
					{
						break;
					}
				}
				timeSpan = deadline - DateTime.UtcNow;
				if (timeSpan <= TimeSpan.Zero)
				{
					break;
				}
				await Task.WhenAny(Task.Delay(TimeSpan.FromMilliseconds(Math.Min(50.0, timeSpan.TotalMilliseconds))), cancelled).ConfigureAwait(continueOnCapturedContext: false);
				if (!_systemShuttingDown || generation != Interlocked.Read(ref _shutdownGeneration))
				{
					return;
				}
				timeSpan = deadline - DateTime.UtcNow;
				if (timeSpan <= TimeSpan.Zero)
				{
					break;
				}
				Task<NetworkHelperClient.RgbReply> poll = _o.Link.StatusAsync(Lease(_inGame && PauseInGame()), timeSpan);
				if (await Task.WhenAny(poll, Task.Delay(timeSpan), cancelled).ConfigureAwait(continueOnCapturedContext: false) != poll)
				{
					break;
				}
				r = await poll.ConfigureAwait(continueOnCapturedContext: false);
			}
			timeSpan = deadline - DateTime.UtcNow;
			if (_systemShuttingDown && generation == Interlocked.Read(ref _shutdownGeneration) && !amd.IsCompleted && timeSpan > TimeSpan.Zero)
			{
				await Task.WhenAny(amd, Task.Delay(timeSpan)).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (_systemShuttingDown && generation == Interlocked.Read(ref _shutdownGeneration))
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJr() + (r.Status?.Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd() && r.Status.LifecycleDone) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJS() + amd.IsCompleted + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJs());
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJT() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJt() + ex.GetType().Name);
		}
	}

	private async Task<NetworkHelperClient.RgbReply> OrderedLifecycleAsync(int value, long generation, DateTime deadline, RgbLeaseDto lease)
	{
		NetworkHelperClient.RgbReply rejected = new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gJq(), null, null);
		TimeSpan timeSpan = deadline - DateTime.UtcNow;
		bool flag = timeSpan <= TimeSpan.Zero;
		if (!flag)
		{
			flag = !(await _shutdownCommandGate.WaitAsync(timeSpan).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return rejected;
		}
		bool releaseHere = true;
		try
		{
			lock (_sync)
			{
				if (_stop || generation != _shutdownGeneration || value == 2 != _systemShuttingDown)
				{
					return rejected;
				}
			}
			timeSpan = deadline - DateTime.UtcNow;
			if (timeSpan <= TimeSpan.Zero)
			{
				return rejected;
			}
			Task<NetworkHelperClient.RgbReply> send = _o.Link.LifecycleAsync(value, lease, timeSpan);
			if (await Task.WhenAny(send, Task.Delay(timeSpan)).ConfigureAwait(continueOnCapturedContext: false) != send)
			{
				releaseHere = false;
				_ = send.ContinueWith(delegate(Task<NetworkHelperClient.RgbReply> t)
				{
					_ = t.Exception;
					_shutdownCommandGate.Release();
				}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
				return rejected;
			}
			return await send.ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			if (releaseHere)
			{
				_shutdownCommandGate.Release();
			}
		}
	}

	public void CancelSystemShutdown()
	{
		lock (_sync)
		{
			if (!_systemShuttingDown || _stop)
			{
				return;
			}
			_systemShuttingDown = false;
			_shutdownCancelled?.TrySetResult();
			_cancelShutdownPending = true;
			_cancelGeneration = _shutdownGeneration;
			_lifecycleRetryAtMs = 0L;
		}
		_o.Amd?.CancelSystemShutdown();
		_aura?.CancelSystemShutdown();
		FeedAmd(Scene);
		_kick.Set();
	}

	public void Dispose()
	{
		_stop = true;
		FeedAura(Scene);
		_kick.Set();
		Thread thread = _thread;
		if (thread != null && !thread.Join(2000))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqa(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqB());
		}
		bool flag;
		lock (_sync)
		{
			flag = _saveDueMs != 0;
		}
		if (flag)
		{
			try
			{
				_o.Save();
			}
			catch
			{
			}
		}
		bool flag2;
		lock (_sync)
		{
			flag2 = _amdUserWanted && !_systemShuttingDown;
			_amdUserWanted = false;
		}
		if (flag2)
		{
			_o.Amd?.RequestWrite(RgbAmdWriteReason.UserChange);
		}
		_o.Amd?.Dispose();
		_aura?.Dispose();
		_music?.Dispose();
		if (Shared == this)
		{
			Shared = null;
		}
	}

	private void Loop()
	{
		while (!_stop)
		{
			int value;
			try
			{
				value = Step();
			}
			catch (Exception ex)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqb() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqC() + ex.GetType().Name);
				value = LeaseRenew;
			}
			_kick.WaitOne(Math.Clamp(value, 10, LeaseRenew));
		}
	}

	internal int Step()
	{
		long nowMs = _o.Clock.NowMs;
		int val = LeaseRenew;
		bool flag;
		lock (_sync)
		{
			flag = _saveDueMs != 0L && nowMs >= _saveDueMs;
			if (flag)
			{
				_saveDueMs = 0L;
			}
			else if (_saveDueMs != 0L)
			{
				val = Math.Min(val, (int)Math.Max(1L, _saveDueMs - nowMs));
			}
		}
		if (flag)
		{
			try
			{
				_o.Save();
			}
			catch (Exception ex)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqc(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqD() + ex.GetType().Name);
			}
		}
		if (_systemShuttingDown)
		{
			RaiseIfChanged();
			return LeaseRenew;
		}
		StepRamRoute();
		bool? flag2 = null;
		bool flag3 = false;
		lock (_sync)
		{
			bool? ramConsentPending = _ramConsentPending;
			if (ramConsentPending.HasValue)
			{
				bool valueOrDefault = ramConsentPending.GetValueOrDefault();
				if (nowMs >= _consentRetryAtMs)
				{
					flag2 = valueOrDefault;
					flag3 = _ramConsentUserConfirmed;
					_ramConsentPending = null;
				}
				else
				{
					val = Math.Min(val, (int)Math.Max(1L, _consentRetryAtMs - nowMs));
				}
			}
		}
		if (flag2.GetValueOrDefault() && !flag3)
		{
			NetworkHelperClient.RgbReply rgbReply = Call(() => _o.Link.StatusAsync(null));
			lock (_sync)
			{
				RgbSettings rgbSettings = RgbOf(_o.Settings());
				RgbRamDto rgbRamDto = rgbReply.Status?.Ram;
				bool flag4 = rgbReply.Reached && rgbReply.Ok && !rgbReply.OldHelper && !IsUnavailable(rgbReply);
				bool flag5 = rgbRamDto != null && (RgbRamClass.Supported(rgbRamDto.Smbios) || RgbRamClass.DiagnosticOnly(rgbRamDto.Smbios));
				if (!rgbSettings.RamConsent || _ramConsentUserConfirmed || !flag4 || !flag5 || rgbRamDto.Consent || rgbRamDto.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jV())
				{
					flag2 = null;
					if (rgbSettings.RamConsent && !_ramConsentUserConfirmed && !flag4 && !rgbReply.OldHelper)
					{
						bool valueOrDefault2 = _ramConsentPending.GetValueOrDefault();
						if (!_ramConsentPending.HasValue)
						{
							valueOrDefault2 = true;
							_ramConsentPending = valueOrDefault2;
						}
						_consentRetryAtMs = nowMs + DownBackoffMs();
					}
				}
				else if (_ramConsentPending.GetValueOrDefault())
				{
					_ramConsentPending = null;
				}
			}
		}
		if (flag2.HasValue)
		{
			bool c = flag2.GetValueOrDefault();
			NetworkHelperClient.RgbReply rgbReply2 = Call(() => _o.Link.RamConsentAsync(c));
			lock (_sync)
			{
				if (!rgbReply2.Reached || IsUnavailable(rgbReply2))
				{
					bool valueOrDefault3 = _ramConsentPending.GetValueOrDefault();
					if (!_ramConsentPending.HasValue)
					{
						valueOrDefault3 = c;
						_ramConsentPending = valueOrDefault3;
					}
					_consentRetryAtMs = nowMs + DownBackoffMs();
				}
				else if (!rgbReply2.Ok && !rgbReply2.OldHelper && _consentTries < 3)
				{
					_consentTries++;
					bool valueOrDefault4 = _ramConsentPending.GetValueOrDefault();
					if (!_ramConsentPending.HasValue)
					{
						valueOrDefault4 = c;
						_ramConsentPending = valueOrDefault4;
					}
					_consentRetryAtMs = nowMs + LeaseRenew;
				}
			}
		}
		bool? flag6 = null;
		lock (_sync)
		{
			bool? blockPending = _blockPending;
			if (blockPending.HasValue)
			{
				bool valueOrDefault5 = blockPending.GetValueOrDefault();
				if (_helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
				{
					if (nowMs >= _blockRetryAtMs)
					{
						flag6 = valueOrDefault5;
						_blockPending = null;
					}
					else
					{
						val = Math.Min(val, (int)Math.Max(1L, _blockRetryAtMs - nowMs));
					}
				}
			}
		}
		if (flag6.HasValue)
		{
			bool valueOrDefault6 = flag6.GetValueOrDefault();
			NetworkHelperClient.RgbReply rgbReply3;
			try
			{
				rgbReply3 = _o.Link.ConflictBlockAsync(valueOrDefault6).GetAwaiter().GetResult();
			}
			catch (Exception ex2)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqd() + ex2.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqE() + ex2.GetType().Name);
				rgbReply3 = new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
			}
			lock (_sync)
			{
				if (rgbReply3.OldHelper)
				{
					_blockUnsupported = true;
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqe(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqF());
				}
				else if ((!rgbReply3.Reached || IsUnavailable(rgbReply3) || !rgbReply3.Ok) && _blockTries < 3)
				{
					_blockTries++;
					bool valueOrDefault7 = _blockPending.GetValueOrDefault();
					if (!_blockPending.HasValue)
					{
						valueOrDefault7 = valueOrDefault6;
						_blockPending = valueOrDefault7;
					}
					_blockRetryAtMs = nowMs + LeaseRenew;
				}
				else if (rgbReply3.Ok)
				{
					_blockTries = 0;
					RgbStatusDto status = rgbReply3.Status;
					if (status != null)
					{
						_status = status;
					}
				}
			}
			if (rgbReply3.Ok)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqf() + (valueOrDefault6 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()));
			}
		}
		bool flag7 = PauseInGame();
		bool flag8;
		bool flag9;
		lock (_sync)
		{
			bool gameEdge = _gameEdge;
			_gameEdge = false;
			flag8 = _inGame && flag7;
			flag9 = gameEdge && LeaseWantedLocked(nowMs, continueChain: true);
		}
		if (flag9)
		{
			SendLease(flag8, nowMs);
			lock (_sync)
			{
				_lastLeaseMs = nowMs;
			}
		}
		val = Math.Min(val, SendIfDue(nowMs, flag8));
		SyncMusic(flag8);
		val = Math.Min(val, AmdUserIfDue(nowMs));
		val = Math.Min(val, LeaseIfDue(nowMs, flag8));
		val = Math.Min(val, UsbRecoveryIfDue());
		val = Math.Min(val, RescanIfDue(nowMs, flag8));
		_o.Amd?.Pulse();
		SystemLifecycleIfDue(nowMs, flag8);
		RaiseIfChanged();
		return val;
	}

	private void SystemLifecycleIfDue(long now, bool inGame)
	{
		if (_systemShuttingDown || _stop)
		{
			return;
		}
		if (!Scene.SystemPower)
		{
			bool amdStartupPending;
			lock (_sync)
			{
				amdStartupPending = _amdStartupPending;
				_amdStartupPending = false;
			}
			if (amdStartupPending)
			{
				_o.Amd?.CompleteSystemStartup();
			}
			_aura?.CompleteSystemStartup();
		}
		bool cancelShutdownPending;
		lock (_sync)
		{
			if (_helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || now < _lifecycleRetryAtMs)
			{
				return;
			}
			cancelShutdownPending = _cancelShutdownPending;
			_cancelShutdownPending = false;
		}
		if (cancelShutdownPending)
		{
			Task shutdownTask;
			lock (_sync)
			{
				shutdownTask = _shutdownTask;
			}
			if (shutdownTask != null && !shutdownTask.IsCompleted)
			{
				lock (_sync)
				{
					_cancelShutdownPending = true;
					return;
				}
			}
			NetworkHelperClient.RgbReply rgbReply = LifecycleCall(3, inGame);
			lock (_sync)
			{
				if (_systemShuttingDown || _cancelGeneration != _shutdownGeneration)
				{
					return;
				}
				_lifecycleReadySent = rgbReply.Ok;
				if (!rgbReply.Ok && !rgbReply.OldHelper)
				{
					_cancelShutdownPending = true;
					_lifecycleRetryAtMs = now + LeaseRenew;
				}
			}
		}
		if (_systemShuttingDown || !Scene.SystemPower)
		{
			return;
		}
		bool flag;
		lock (_sync)
		{
			int num;
			if (!_lifecycleReadySent && !_lifecycleUnsupported && !_userDirty && !_autoDirty && _lastSentFp != null && now - _lastLeaseSentMs < 15000)
			{
				if (_aura != null && !(_status?.Ram?.Route != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA()) && EffectiveRamConsent(RgbOf(_o.Settings()), _status.Ram))
				{
					RgbRamDto ram = _status.Ram;
					if (ram != null && ram.Consent && !ram.Tripped)
					{
						num = ((_aura?.Scanned ?? false) ? 1 : 0);
						goto IL_02c8;
					}
				}
				num = 1;
			}
			else
			{
				num = 0;
			}
			goto IL_02c8;
			IL_02c8:
			flag = (byte)num != 0;
		}
		if (flag)
		{
			NetworkHelperClient.RgbReply rgbReply2 = LifecycleCall(1, inGame);
			if (rgbReply2.Ok)
			{
				_aura?.CompleteSystemStartup();
			}
			lock (_sync)
			{
				_lifecycleReadySent = rgbReply2.Ok;
				if (!rgbReply2.Ok)
				{
					_lifecycleRetryAtMs = now + LeaseRenew;
				}
			}
			if (rgbReply2.Ok)
			{
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqG() + Math.Max(0L, now - _startupAtMs) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqg() + (_o.Amd == null || _o.Amd.Scanned));
			}
		}
		bool flag2;
		lock (_sync)
		{
			flag2 = _amdStartupPending && _lifecycleReadySent && (_o.Amd?.Scanned ?? false);
		}
		if (flag2)
		{
			lock (_sync)
			{
				_amdStartupPending = false;
			}
			_o.Amd?.CompleteSystemStartup();
		}
	}

	private NetworkHelperClient.RgbReply LifecycleCall(int value, bool inGame)
	{
		NetworkHelperClient.RgbReply rgbReply;
		try
		{
			if (value == 3)
			{
				long cancelGeneration;
				lock (_sync)
				{
					cancelGeneration = _cancelGeneration;
				}
				rgbReply = OrderedLifecycleAsync(3, cancelGeneration, DateTime.UtcNow.AddSeconds(4.0), Lease(inGame)).GetAwaiter().GetResult();
			}
			else
			{
				rgbReply = _o.Link.LifecycleAsync(value, Lease(inGame)).GetAwaiter().GetResult();
			}
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqH() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqh() + ex.GetType().Name);
			rgbReply = new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
		}
		lock (_sync)
		{
			if (rgbReply.OldHelper)
			{
				_lifecycleUnsupported = true;
			}
			RgbStatusDto status = rgbReply.Status;
			if (status != null)
			{
				_status = status;
			}
		}
		return rgbReply;
	}

	private int SendIfDue(long now, bool inGame)
	{
		if (_systemShuttingDown)
		{
			return LeaseRenew;
		}
		RgbSettings rgbSettings = RgbOf(_o.Settings());
		bool userDirty;
		lock (_sync)
		{
			if (rgbSettings.Configured && _contacted && _helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && DateTime.UtcNow - _lastSentUtc > LeaseRefresh && _lastSentUtc != DateTime.MinValue)
			{
				_autoDirty = true;
			}
			userDirty = _userDirty;
			bool flag = _autoDirty && !inGame;
			if (!rgbSettings.Configured || (!userDirty && !flag))
			{
				return LeaseRenew;
			}
			if (_helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL())
			{
				if (userDirty)
				{
					_autoDirty = true;
				}
				_userDirty = false;
				return LeaseRenew;
			}
			if ((!userDirty || _helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp()) && now < _applyRetryAtMs)
			{
				return (int)Math.Max(1L, _applyRetryAtMs - now);
			}
			if (now - _lastSendMs < 50)
			{
				return (int)Math.Max(1L, 50 - (now - _lastSendMs));
			}
			_userDirty = false;
			if (flag)
			{
				_autoDirty = false;
			}
		}
		RgbSceneDto dto = RgbSceneBuilder.ForHelper(rgbSettings, _o.Clock.UtcNow);
		string text = Fingerprint(dto);
		lock (_sync)
		{
			bool flag2 = Math.Abs(dto.PremUntilUnix - _lastSentUntil) < (long)LeaseRefresh.TotalSeconds && dto.PremUntilUnix == 0 == (_lastSentUntil == 0);
			if (!userDirty && text == _lastSentFp && flag2 && _helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && _contacted)
			{
				return LeaseRenew;
			}
			dto.Rev = ++_seq;
			_lastSendMs = now;
		}
		NetworkHelperClient.RgbReply rgbReply = Call(() => _o.Link.ApplyAsync(dto));
		lock (_sync)
		{
			if (rgbReply.Reached && rgbReply.Ok)
			{
				_lastSentFp = text;
				_lastSentUntil = dto.PremUntilUnix;
				_lastSentUtc = DateTime.UtcNow;
				_applyAckAtMs = now;
				_applyAckOn = dto.On;
			}
			else if (!rgbReply.Reached || IsUnavailable(rgbReply))
			{
				_autoDirty = true;
				_applyRetryAtMs = now + DownBackoffMs();
			}
			else if (!rgbReply.OldHelper)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqI() + rgbReply.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqi() + rgbReply.Error + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
		}
		return LeaseRenew;
	}

	private int LeaseIfDue(long now, bool inGame)
	{
		int num2;
		lock (_sync)
		{
			if (!LeaseWantedLocked(now, inGame))
			{
				return LeaseRenew;
			}
			string helper = _helper;
			int num;
			if (!(helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL()))
			{
				if (helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp())
				{
					num = DownBackoffMs();
				}
				else
				{
					bool flag = !inGame && _tabVisible;
					if (flag)
					{
						RgbStatusDto status = _status;
						bool flag2 = (status != null && status.Scanning) || _usbRecoveryInFlight;
						if (!flag2)
						{
							string text = _status?.UsbRecoveryState;
							flag2 = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHy() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqJ() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqj() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqK()) ? true : false);
						}
						flag = flag2;
					}
					num = (flag ? 1000 : LeaseRenew);
				}
			}
			else
			{
				num = 60000;
			}
			num2 = num;
			if (now - _lastLeaseMs < num2)
			{
				return (int)Math.Max(1L, num2 - (now - _lastLeaseMs));
			}
			_lastLeaseMs = now;
		}
		SendLease(inGame, now);
		return Math.Min(num2, LeaseRenew);
	}

	private bool LeaseWantedLocked(long now, bool continueChain)
	{
		if (RgbOf(_o.Settings()).Configured || _tabVisible)
		{
			return true;
		}
		if (continueChain)
		{
			return now - _lastLeaseSentMs < 15000;
		}
		return false;
	}

	private void SendLease(bool game, long now)
	{
		NetworkHelperClient.RgbReply rgbReply = Call(() => _o.Link.StatusAsync(Lease(game)));
		if (rgbReply.Reached && !rgbReply.OldHelper)
		{
			lock (_sync)
			{
				_lastLeaseSentMs = now;
			}
		}
		FeedAura(Scene);
	}

	private int AmdUserIfDue(long now)
	{
		lock (_sync)
		{
			if (!_amdUserWanted)
			{
				return LeaseRenew;
			}
			long num = now - _lastAmdUserMs;
			if (num < 250)
			{
				return (int)Math.Max(1L, 250 - num);
			}
			_amdUserWanted = false;
			_lastAmdUserMs = now;
		}
		_o.Amd?.RequestWrite(RgbAmdWriteReason.UserChange);
		return LeaseRenew;
	}

	private int RescanIfDue(long now, bool inGame)
	{
		bool recover;
		lock (_sync)
		{
			if (_usbRecoveryInFlight)
			{
				return LeaseRenew;
			}
			if (!_rescanWanted && !_recoveryWanted)
			{
				return LeaseRenew;
			}
			if (_helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || !_contacted)
			{
				CancelQueuedRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv());
				return LeaseRenew;
			}
			recover = _recoveryWanted;
			if (recover)
			{
				RgbStatusDto status = _status;
				if (status == null || !(status.OffReason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDT()) || !status.RecoveryAvailable)
				{
					CancelQueuedRecovery((_status?.OffReason == null) ? null : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fdB());
					return LeaseRenew;
				}
			}
			long num = now - _lastRescanMs;
			if (!recover && num < 10000)
			{
				return (int)Math.Max(1L, 10000 - num);
			}
			_recoveryWanted = false;
			_rescanWanted = false;
			_lastRescanMs = now;
		}
		NetworkHelperClient.RgbReply rgbReply = Call(() => recover ? _o.Link.RecoverAsync() : _o.Link.RescanAsync());
		lock (_sync)
		{
			if (recover)
			{
				_recoveryInFlight = false;
				ref string? recoveryIssue = ref _recoveryIssue;
				string text = (rgbReply.Ok ? null : ((!rgbReply.Reached) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv() : (rgbReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO() : (rgbReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHu()))));
				recoveryIssue = text;
				RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqk() + rgbReply.Ok + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DL() + (_recoveryIssue ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqL());
			}
			else if (!rgbReply.Reached || IsUnavailable(rgbReply))
			{
				_rescanWanted = true;
			}
			_lastLeaseMs = -4611686018427387904L;
		}
		return 1;
	}

	private int DownBackoffMs()
	{
		int num = Math.Clamp(_downStreak - 1, 0, 5);
		return (int)Math.Min(15000L << num, 300000L);
	}

	private RgbLeaseDto Lease(bool game)
	{
		return new RgbLeaseDto
		{
			Game = game,
			GpuBusy = SafeBusy()
		};
	}

	private bool SafeBusy()
	{
		try
		{
			return _o.GpuBusy();
		}
		catch
		{
			return true;
		}
	}

	private NetworkHelperClient.RgbReply Call(Func<Task<NetworkHelperClient.RgbReply>> op)
	{
		NetworkHelperClient.RgbReply rgbReply;
		try
		{
			rgbReply = op().GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gql() + ex.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqM() + ex.GetType().Name);
			rgbReply = new NetworkHelperClient.RgbReply(Reached: false, Ok: false, OldHelper: false, null, null, null);
		}
		OnReply(rgbReply);
		return rgbReply;
	}

	// Two misses in a row mean the helper pipe is really dead (stopped or
	// mis-registered service), not a hiccup. Ask the app to repair and (re)start
	// the helper service; EnsureServiceRunning's own cooldowns keep this from
	// spamming sc.exe, and its shutdown gate keeps it away from the exit path.
	private void KickHelperService()
	{
		Func<Task>? ensure = _o.EnsureHelper;
		if (ensure == null)
		{
			return;
		}
		_ = Task.Run(async delegate
		{
			try
			{
				await ensure().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				RgbLog.Once("rgb-ensure-" + ex.GetType().Name, "rgb helper ensure failed: " + ex.GetType().Name + " — " + ex.Message);
			}
		});
	}

	private void OnReply(NetworkHelperClient.RgbReply r)
	{
		RgbDiagnosticJournal.Current?.State(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqm(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqN() + r.Reached + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CpW() + r.OldHelper + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqn() + IsUnavailable(r));
		RgbStatusDto status = r.Status;
		if (status != null)
		{
			RgbDiagnosticState.Capture(status);
		}
		RgbSettings rgbSettings = RgbOf(_o.Settings());
		bool configured = rgbSettings.Configured;
		IReadOnlyList<string> readOnlyList = null;
		lock (_sync)
		{
			bool ramConsent = rgbSettings.RamConsent;
			if (!r.Reached || IsUnavailable(r))
			{
				CancelQueuedRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv());
				if (r.Reached && _helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp())
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqO(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqo());
				}
				if (_helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL())
				{
					_helper = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfp();
				}
				if (_downStreak < 16)
				{
					_downStreak++;
				}
				if (_downStreak == 2)
				{
					// two misses in a row: not a hiccup - ask the app to repair and
					// (re)start the helper service instead of waiting for a restart
					KickHelperService();
				}
				FeedAura(Scene);
				return;
			}
			_downStreak = 0;
			if (r.OldHelper)
			{
				CancelQueuedRecovery(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO());
				if (_helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL())
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqp());
				}
				_helper = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vL();
				if (configured)
				{
					_autoDirty = true;
				}
				FeedAura(Scene);
				return;
			}
			bool num = _contacted && _helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			_helper = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			_contacted = true;
			if (num)
			{
				_mismatchPushed = false;
				_consentTries = 0;
				_lifecycleReadySent = false;
				_lifecycleUnsupported = false;
				if (configured)
				{
					_autoDirty = true;
				}
			}
			RgbStatusDto status2 = r.Status;
			if (status2 != null)
			{
				_status = status2;
				if (r.Ok && status2.OffReason == null)
				{
					CancelQueuedRecovery(null);
					if (!_recoveryInFlight)
					{
						_recoveryIssue = null;
					}
				}
				readOnlyList = status2.ConflictSources;
				if (configured && status2.Lifecycle == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDA() && _lifecycleReadySent && !_systemShuttingDown)
				{
					_lifecycleReadySent = false;
					_autoDirty = true;
					_lastSentFp = null;
				}
				if (configured && !status2.Configured && !_mismatchPushed)
				{
					_mismatchPushed = true;
					_autoDirty = true;
				}
				RgbRamDto ram = status2.Ram;
				if (ram != null)
				{
					if (ram.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jV() && !ram.Consent && !_ramConsentUserConfirmed)
					{
						if (ramConsent || _ramConsentPending.GetValueOrDefault())
						{
							rgbSettings.RamConsent = false;
							_ramConsentPending = null;
							_consentTries = 0;
							_consentRetryAtMs = 0L;
							_saveDueMs = _o.Clock.NowMs + 1000;
							RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqq());
						}
					}
					else if (ram.Consent == ramConsent)
					{
						_consentTries = 0;
						_ramConsentUserConfirmed = false;
					}
					else
					{
						bool? ramConsentPending;
						if (ram.Tripped && !ram.Consent)
						{
							ramConsentPending = _ramConsentPending;
							if (!ramConsentPending.HasValue)
							{
								rgbSettings.RamConsent = false;
								_ramConsentPending = null;
								_consentTries = 0;
								_saveDueMs = _o.Clock.NowMs + 1000;
								RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqR(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqr());
								goto IL_0423;
							}
						}
						ramConsentPending = _ramConsentPending;
						if (!ramConsentPending.HasValue && _consentTries < 3 && (!ramConsent || _ramConsentUserConfirmed || RgbRamClass.Supported(ram.Smbios) || RgbRamClass.DiagnosticOnly(ram.Smbios)))
						{
							_consentTries++;
							_ramConsentPending = ramConsent;
						}
					}
				}
				goto IL_0423;
			}
			goto end_IL_00a8;
			IL_0423:
			if (status2.Block == rgbSettings.ConflictBlock)
			{
				_blockTries = 0;
			}
			else
			{
				bool? blockPending = _blockPending;
				if (!blockPending.HasValue && _blockTries < 3 && !_blockUnsupported)
				{
					_blockTries++;
					_blockPending = rgbSettings.ConflictBlock;
				}
			}
			if (_tabVisible && status2.OffReason == null && !status2.Scanned && !status2.Scanning && !_firstViewRescanDone)
			{
				_firstViewRescanDone = true;
				_rescanWanted = true;
			}
			end_IL_00a8:;
		}
		if (readOnlyList != null || _aura != null)
		{
			FeedAmd(Scene, readOnlyList);
		}
	}

	private static bool IsUnavailable(NetworkHelperClient.RgbReply r)
	{
		if (r.Reached && !r.Ok)
		{
			return string.Equals(r.Error, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqS(), StringComparison.Ordinal);
		}
		return false;
	}

	internal static AuraDramHost? SelectAuraTestHost(bool manual, AuraDramHost? fixture)
	{
		if (!manual)
		{
			return null;
		}
		return fixture;
	}

	private void FeedAura(RgbScene scene)
	{
		if (_aura == null)
		{
			return;
		}
		bool configured;
		bool flag2;
		bool paused;
		long epoch;
		int valueOrDefault;
		int expectedModules;
		long leaseUntil;
		lock (_sync)
		{
			RgbSettings rgbSettings = RgbOf(_o.Settings());
			configured = rgbSettings.Configured;
			int num;
			if (!_stop && !_ramRouteSwitching && _helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				RgbStatusDto status = _status;
				if (status != null && status.LeaseOk && status.Configured)
				{
					RgbRamDto ram = _status.Ram;
					if (ram != null && ram.Consent && !ram.Tripped && ram.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() && ram.RouteReady && ram.AuraAvailable && _status.Transports?.Smbus == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqs() && _status.OffReason == null)
					{
						num = (EffectiveRamConsent(rgbSettings, _status.Ram) ? 1 : 0);
						goto IL_021a;
					}
				}
			}
			num = 0;
			goto IL_021a;
			IL_012f:
			bool flag;
			int num2;
			flag2 = (byte)((flag ? 1 : 0) & num2) != 0;
			flag2 &= _o.Amd == null || (_o.Amd.Scanned && !_o.Amd.OtherAsusDomain);
			paused = _inGame && rgbSettings.PauseInGame;
			epoch = _status?.EpochMs ?? 0;
			valueOrDefault = (_status?.Ram?.AuraScope).GetValueOrDefault();
			expectedModules = ((_status?.Ram?.Smbios == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fkL()) ? 2 : 0);
			leaseUntil = _lastLeaseSentMs + 15000;
			goto end_IL_0014;
			IL_021a:
			flag2 = (byte)num != 0;
			flag = flag2;
			int? num3 = _status?.Ram?.AuraScope;
			if (num3.HasValue)
			{
				int valueOrDefault2 = num3.GetValueOrDefault();
				if (valueOrDefault2 >= 0)
				{
					num2 = ((valueOrDefault2 <= 3) ? 1 : 0);
					goto IL_012f;
				}
			}
			num2 = 0;
			goto IL_012f;
			end_IL_0014:;
		}
		_aura.SetInputs(scene, flag2, paused, epoch, configured, leaseUntil, valueOrDefault, expectedModules);
	}

	private static bool EffectiveRamConsent(RgbSettings rgb, RgbRamDto? ram)
	{
		if (rgb.RamConsent)
		{
			if (!(ram?.Route != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA()) && RgbRamClass.DiagnosticOnly(ram.Smbios))
			{
				return rgb.AuraLightingConsent;
			}
			return true;
		}
		return false;
	}

	private void FeedAmd(RgbScene scene, IReadOnlyList<string>? sources = null)
	{
		FeedAura(scene);
		RgbAmdHost amd = _o.Amd;
		if (amd == null)
		{
			return;
		}
		bool flag = PauseInGame();
		bool inGame;
		bool inGame2;
		long epochMs;
		IReadOnlyList<string> readOnlyList;
		bool flag2;
		lock (_sync)
		{
			inGame = _inGame && flag;
			inGame2 = _inGame;
			epochMs = ((!(_helper == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())) ? 0 : (_status?.EpochMs ?? 0));
			readOnlyList = sources ?? _status?.ConflictSources;
			flag2 = _status?.Ram?.Route == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA() || _ramRoutePending == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.KA();
			if (flag2)
			{
				readOnlyList = (readOnlyList ?? Array.Empty<string>()).Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.hd()).Distinct<string>(StringComparer.Ordinal).ToArray();
			}
		}
		amd.SetInputs(scene, inGame, readOnlyList, epochMs, inGame2, RgbOf(_o.Settings()).SapphireIntent, flag2);
	}

	private void RaiseIfChanged()
	{
		string text;
		try
		{
			text = JsonSerializer.Serialize(BuildWebState());
		}
		catch (Exception ex)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqT(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqt() + ex.GetType().Name);
			return;
		}
		lock (_sync)
		{
			if (text == _stateFp)
			{
				return;
			}
			_stateFp = text;
		}
		try
		{
			this.StateChanged?.Invoke();
		}
		catch (Exception ex2)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqU(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqu() + ex2.GetType().Name);
		}
	}

	private static string Fingerprint(RgbSceneDto dto)
	{
		return JsonSerializer.Serialize(new RgbSceneDto
		{
			V = dto.V,
			Rev = 0L,
			On = dto.On,
			SleepOff = dto.SleepOff,
			Looks = dto.Looks,
			DevOn = dto.DevOn,
			Prem = dto.Prem,
			PremUntilUnix = 0L,
			Smooth = dto.Smooth,
			ArgbLeds = dto.ArgbLeds,
			ArgbSegments = dto.ArgbSegments,
			DevOpt = dto.DevOpt,
			Mine = dto.Mine,
			PowerFx = dto.PowerFx,
			SystemPower = dto.SystemPower
		});
	}

	internal static RgbSettings RgbOf(AgentSettings s)
	{
		return s.Rgb ?? (s.Rgb = new RgbSettings());
	}

	public void RequestUsbRecovery()
	{
		lock (_sync)
		{
			if (_stop || _systemShuttingDown || _usbRecoveryInFlight || _helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				return;
			}
			RgbStatusDto status = _status;
			if (status == null || !status.UsbRecoveryAvailable)
			{
				return;
			}
			_usbRecoveryWanted = (_usbRecoveryInFlight = (_usbRecoveryWatching = true));
			_usbRecoveryBaseline = _status.UsbRecoverySequence;
			_usbRecoveryEpoch = _status.EpochMs;
			_usbRecoveryIssue = null;
			_rescanWanted = false;
		}
		_kick.Set();
	}

	private int UsbRecoveryIfDue()
	{
		lock (_sync)
		{
			if (!_usbRecoveryWanted)
			{
				return LeaseRenew;
			}
			_usbRecoveryWanted = false;
			if (_stop || _systemShuttingDown || _helper != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				goto IL_0064;
			}
			RgbStatusDto status = _status;
			if (status == null || !status.UsbRecoveryAvailable)
			{
				goto IL_0064;
			}
			goto end_IL_0009;
			IL_0064:
			_usbRecoveryInFlight = (_usbRecoveryWatching = false);
			_usbRecoveryIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqV();
			return LeaseRenew;
			end_IL_0009:;
		}
		NetworkHelperClient.RgbReply rgbReply = Call(() => _o.Link.UsbRecoverAsync());
		lock (_sync)
		{
			if (!rgbReply.Ok)
			{
				_usbRecoveryInFlight = false;
				if (rgbReply.Reached)
				{
					_usbRecoveryWatching = false;
				}
				ref string? usbRecoveryIssue = ref _usbRecoveryIssue;
				string text = ((!rgbReply.Reached) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fDv() : (rgbReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EzO() : (rgbReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHu())));
				usbRecoveryIssue = text;
			}
			_lastLeaseMs = -4611686018427387904L;
		}
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gqv() + rgbReply.Ok + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DL() + (_usbRecoveryIssue ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqL());
		return 1;
	}

	private void UsbRecoveryWebState(RgbWebStateDto view)
	{
		lock (_sync)
		{
			if (_usbRecoveryWatching)
			{
				RgbStatusDto status = _status;
				if (status != null)
				{
					if (status.EpochMs != _usbRecoveryEpoch || status.UsbRecoverySequence < _usbRecoveryBaseline)
					{
						_usbRecoveryInFlight = (_usbRecoveryWanted = (_usbRecoveryWatching = false));
						_usbRecoveryIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhC();
					}
					else
					{
						bool flag = status.UsbRecoverySequence > _usbRecoveryBaseline;
						if (flag)
						{
							string usbRecoveryState = status.UsbRecoveryState;
							flag = ((usbRecoveryState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA() || usbRecoveryState == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fhA()) ? true : false);
						}
						if (flag)
						{
							_usbRecoveryInFlight = (_usbRecoveryWatching = false);
							_usbRecoveryIssue = null;
						}
					}
				}
			}
			if (_systemShuttingDown && _usbRecoveryWanted)
			{
				_usbRecoveryWanted = (_usbRecoveryInFlight = (_usbRecoveryWatching = false));
				_usbRecoveryIssue = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GqV();
			}
			view.UsbRecoveryAvailable &= !_usbRecoveryInFlight && !_systemShuttingDown;
			if (_usbRecoveryInFlight && (_status?.UsbRecoverySequence ?? 0) <= _usbRecoveryBaseline)
			{
				view.UsbRecoveryState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fHy();
			}
			if (_usbRecoveryIssue != null)
			{
				view.UsbRecoveryState = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA();
				view.UsbRecoveryError = _usbRecoveryIssue;
			}
		}
	}
}
