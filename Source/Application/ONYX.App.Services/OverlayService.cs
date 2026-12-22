using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class OverlayService : IDisposable
{
	private sealed class HotkeyWindow : NativeWindow, IDisposable
	{
		private const int WM_TOGGLE = 3600;

		private const int WM_EDIT_TOGGLE = 3601;

		private const int WM_KEY = 3602;

		private readonly Action _onHotkey;

		private readonly Action _onEditToggle;

		private readonly HotkeyRegistrar _reg;

		private readonly IDisposable _keys;

		private uint _mod;

		private uint _vk;

		private uint _editMod;

		private uint _editVk;

		private long _lastFire;

		private long _lastEditFire;

		private bool _toggleHeld;

		private bool _editHeld;

		private long _toggleDownAt;

		private long _editDownAt;

		private volatile bool _suspended;

		[DllImport("user32.dll")]
		private static extern bool PostMessage(nint hWnd, int msg, nint wParam, nint lParam);

		public HotkeyWindow(Action onHotkey, Action onEditToggle, uint mod, uint vk, uint editMod, uint editVk)
		{
			_onHotkey = onHotkey;
			_onEditToggle = onEditToggle;
			CreateHandle(new CreateParams());
			_mod = mod;
			_vk = vk;
			_editMod = editMod;
			_editVk = editVk;
			_reg = new HotkeyRegistrar(new HotkeyRegistrar.Slot[2]
			{
				new HotkeyRegistrar.Slot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Sl(), () => (Mod: _mod, Vk: _vk), delegate
				{
					if (!_suspended && ToggleDue())
					{
						try
						{
							PostMessage(base.Handle, 3600, IntPtr.Zero, IntPtr.Zero);
						}
						catch
						{
						}
					}
				}),
				new HotkeyRegistrar.Slot(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.akz(), () => (Mod: _editMod, Vk: _editVk), delegate
				{
					if (!_suspended && EditDue())
					{
						try
						{
							PostMessage(base.Handle, 3601, IntPtr.Zero, IntPtr.Zero);
						}
						catch
						{
						}
					}
				})
			});
			_keys = KeyListener.Subscribe(OnListenerKey);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GJM());
		}

		public bool Rearm()
		{
			return KeyListener.Live;
		}

		public bool Rebind(uint mod, uint vk)
		{
			_mod = mod;
			_vk = vk;
			_reg.Sync();
			return KeyListener.Live;
		}

		public bool RebindEdit(uint mod, uint vk)
		{
			_editMod = mod;
			_editVk = vk;
			_reg.Sync();
			return KeyListener.Live;
		}

		public void SetSuspended(bool v)
		{
			_suspended = v;
			_reg.SetSuspended(v);
		}

		private bool ToggleDue()
		{
			if (!HotkeyRules.FirstOfTwoPaths(Environment.TickCount64, _lastFire))
			{
				return false;
			}
			_lastFire = Environment.TickCount64;
			return true;
		}

		private bool EditDue()
		{
			if (!HotkeyRules.FirstOfTwoPaths(Environment.TickCount64, _lastEditFire))
			{
				return false;
			}
			_lastEditFire = Environment.TickCount64;
			return true;
		}

		private void OnListenerKey(KeyListener.Key k)
		{
			if (k.Vk == _vk || k.Vk == _editVk)
			{
				nint handle = base.Handle;
				if (handle != IntPtr.Zero)
				{
					PostMessage(handle, 3602, (nint)k.TimeMs, (nint)(uint)((int)k.Vk | (k.Up ? 65536 : 0) | (int)((k.Mods & 0xF) << 20)));
				}
			}
		}

		private void OnKey(uint vk, bool up, uint mods)
		{
			if (_suspended)
			{
				return;
			}
			bool flag = !up;
			if (up && vk == _vk)
			{
				_toggleHeld = false;
			}
			if (up && vk == _editVk)
			{
				_editHeld = false;
			}
			if (flag && vk == _vk && ModsMatch(_mod, mods) && HotkeyPress(ref _toggleHeld, ref _toggleDownAt, Environment.TickCount64) && ToggleDue())
			{
				try
				{
					PostMessage(base.Handle, 3600, IntPtr.Zero, IntPtr.Zero);
				}
				catch
				{
				}
			}
			if (!flag || vk != _editVk || !ModsMatch(_editMod, mods) || !HotkeyPress(ref _editHeld, ref _editDownAt, Environment.TickCount64) || !EditDue())
			{
				return;
			}
			try
			{
				PostMessage(base.Handle, 3601, IntPtr.Zero, IntPtr.Zero);
			}
			catch
			{
			}
		}

		protected override void WndProc(ref Message m)
		{
			switch (m.Msg)
			{
			case 3600:
				try
				{
					_onHotkey();
					break;
				}
				catch
				{
					break;
				}
			case 3601:
				try
				{
					_onEditToggle();
					break;
				}
				catch
				{
					break;
				}
			case 3602:
			{
				uint num = (uint)m.LParam;
				try
				{
					OnKey(num & 0xFFFFu, (num & 0x10000) != 0, (num >> 20) & 0xFu);
					break;
				}
				catch
				{
					break;
				}
			}
			default:
				base.WndProc(ref m);
				break;
			}
		}

		public void Dispose()
		{
			_keys.Dispose();
			_reg.Dispose();
			try
			{
				DestroyHandle();
			}
			catch
			{
			}
		}
	}

	private readonly AgentSettingsService _settings;

	private readonly GameTrackerService _gameTracker;

	private readonly HealthMonitorService _health;

	private readonly Func<double?>? _netDown;

	private readonly Func<double?>? _netUp;

	private readonly Timer _timer = new Timer
	{
		Interval = 500
	};

	private readonly Timer _editPulse = new Timer
	{
		Interval = 45
	};

	private readonly Timer _clockTick = new Timer
	{
		Interval = 200
	};

	private readonly HotkeyWindow _hotkey;

	private OverlayWindow? _window;

	private readonly RtssHudBridge _rtss = new RtssHudBridge(null, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDI(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cHx());

	private readonly RtssFpsSource _rtssFps = new RtssFpsSource();

	private string _lastFpsSource = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();

	private long _lastFpsLog;

	private bool _editMode;

	private long _editTouched;

	internal const int EditQuietMs = 3000;

	internal const int EditCountdownMs = 5000;

	private int _editLeft;

	// (former _lastOnMode field replaced by persisted settings.OverlayLastOnMode)

	private const int HookRearmMs = 30000;

	private long _lastRearm = Environment.TickCount64;

	private bool _rearmFailLogged;

	private bool _preview;

	private const int SensorSweepFloorMs = 120;

	private readonly List<float> _deskSpark = new List<float>();

	internal const int RepeatStaleMs = 1100;

	public string RtssStateText => _rtss.State.ToString();

	public string RtssGameExe => _rtss.HookedExe;

	public bool EditModeOn => _editMode;

	public int EditCountdown => _editLeft;

	public bool Enabled => CurrentMode(_settings.Settings) != 0;
	public int Mode => CurrentMode(_settings.Settings);

	private IHudPlacementSink? LiveHud
	{
		get
		{
			OverlayWindow window = _window;
			if (window == null || window.IsDisposed)
			{
				return null;
			}
			return _window;
		}
	}

	public event Action? EnabledChangedByHotkey;

	public event Action? EditModeChanged;

	public OverlayService(AgentSettingsService settings, GameTrackerService gameTracker, HealthMonitorService health, Func<double?>? netDown = null, Func<double?>? netUp = null)
	{
		_settings = settings;
		_gameTracker = gameTracker;
		_health = health;
		_netDown = netDown;
		_netUp = netUp;
		_hotkey = new HotkeyWindow(ToggleFromHotkey, ToggleEditMode, settings.Settings.OverlayHotkeyMod, settings.Settings.OverlayHotkeyVk, settings.Settings.OverlayEditHotkeyMod, settings.Settings.OverlayEditHotkeyVk);
		_timer.Interval = Math.Clamp(settings.Settings.OverlayRefreshMs, 100, 10000);
		_timer.Tick += delegate
		{
			Tick();
		};
		_timer.Start();
		_editPulse.Tick += delegate
		{
			OverlayWindow window2 = _window;
			OverlayWindow overlayWindow = ((window2 != null && !window2.IsDisposed) ? window2 : null);
			var (flag, num) = EditIdle(Environment.TickCount64, _editTouched, overlayWindow != null && (overlayWindow.InSizeMove || overlayWindow.Resizing));
			if (flag)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDP());
				defaultInterpolatedStringHandler.AppendFormatted(8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDp());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
				SetEditMode(on: false);
			}
			else
			{
				if (num != _editLeft)
				{
					_editLeft = num;
					if (overlayWindow != null)
					{
						overlayWindow.EditCountdown = num;
					}
					this.EditModeChanged?.Invoke();
				}
				if (overlayWindow != null)
				{
					OverlayWindow overlayWindow2 = overlayWindow;
					overlayWindow2.Present();
					if (RtssFullTickNow(overlayWindow2, pulse: true))
					{
						_rtss.Tick(RtssInput(_settings.Settings, _gameTracker.IsGameActive), overlayWindow2);
					}
				}
			}
		};
		_clockTick.Tick += delegate
		{
			OverlayWindow window = _window;
			if (window != null && !window.IsDisposed && window.Visible && window.ClockStale)
			{
				window.Present();
			}
		};
	}

	internal static (bool Off, int Left) EditIdle(long now, long touched, bool busy)
	{
		if (busy)
		{
			return (Off: false, Left: 0);
		}
		long num = now - touched;
		if (num >= 8000)
		{
			return (Off: true, Left: 0);
		}
		if (num < 3000)
		{
			return (Off: false, Left: 0);
		}
		return (Off: false, Left: (int)Math.Ceiling((double)(8000 - num) / 1000.0));
	}

	private void SetEditMode(bool on)
	{
		if (_editMode != on)
		{
			_editMode = on;
			_editTouched = Environment.TickCount64;
			_editLeft = 0;
			if (on)
			{
				_editPulse.Start();
			}
			else
			{
				_editPulse.Stop();
			}
			OverlayWindow window = _window;
			if (window != null && !window.IsDisposed)
			{
				_window.EditActive = on;
				_window.EditCountdown = 0;
			}
			Tick();
			this.EditModeChanged?.Invoke();
		}
	}

	public void SetEditModeFromTab(bool on)
	{
		if (on != _editMode)
		{
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDi() + (on ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kv() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kd()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDJ());
		}
		SetEditMode(on);
	}

	private void TouchEdit()
	{
		_editTouched = Environment.TickCount64;
		if (_editLeft != 0)
		{
			_editLeft = 0;
			OverlayWindow window = _window;
			if (window != null && !window.IsDisposed)
			{
				window.EditCountdown = 0;
			}
			this.EditModeChanged?.Invoke();
		}
	}

	private void ToggleEditMode()
	{
		SetEditMode(!_editMode);
	}

	public bool RebindEditHotkey(uint mod, uint vk)
	{
		_settings.Settings.OverlayEditHotkeyMod = mod;
		_settings.Settings.OverlayEditHotkeyVk = vk;
		_settings.Save();
		return _hotkey.RebindEdit(mod, vk);
	}

	public void ApplySettings()
	{
		_timer.Interval = Math.Clamp(_settings.Settings.OverlayRefreshMs, 100, 10000);
		OverlayWindow window = _window;
		if (window != null && !window.IsDisposed)
		{
			_window.ApplyPrefs(_settings.Settings);
		}
	}

	private static int CurrentMode(AgentSettings s)
	{
		if (s.OverlayMode < 0)
		{
			return s.OverlayEnabled ? 1 : 0;
		}
		return Math.Clamp(s.OverlayMode, 0, 2);
	}

	internal static bool ShouldShowHud(int mode, bool inGame, bool preview, bool editMode)
	{
		return (mode == 1 && inGame) || mode == 2 || (preview && mode != 0) || editMode;
	}

	internal static bool HudInteractive(bool editMode, bool tabPreview, bool customMode)
	{
		return editMode;
	}

	public void ToggleFromTray()
	{
		Toggle(fromTray: true);
	}

	private void ToggleFromHotkey()
	{
		Toggle(fromTray: false);
	}

	private void Toggle(bool fromTray)
	{
		AgentSettings settings = _settings.Settings;
		int num = CurrentMode(settings);
		int value = num;
		if (num == 0)
		{
			num = Math.Clamp(settings.OverlayLastOnMode, 1, 2);
		}
		else
		{
			settings.OverlayLastOnMode = num;
			num = 0;
		}
		settings.OverlayMode = num;
		settings.OverlayEnabled = num != 0;
		_settings.Save();
		bool isGameActive = _gameTracker.IsGameActive;
		bool flag = ShouldShowHud(num, isGameActive, _preview, _editMode);
		string[] obj = new string[5]
		{
			fromTray ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDk() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDj() + settings.OverlayHotkeyText() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDK()),
			null,
			null,
			null,
			null
		};
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 3);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDL());
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BMS());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDl());
		defaultInterpolatedStringHandler.AppendFormatted(isGameActive);
		obj[1] = defaultInterpolatedStringHandler.ToStringAndClear();
		obj[2] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDM();
		obj[3] = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDN() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDm());
		obj[4] = ((!flag && num == 1 && !isGameActive) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDn() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		LogService.Info(string.Concat(obj));
		Tick();
		this.EnabledChangedByHotkey?.Invoke();
	}

	private void RearmHotkeyIfDue()
	{
		if (Environment.TickCount64 - _lastRearm >= 30000)
		{
			_lastRearm = Environment.TickCount64;
			if (_hotkey.Rearm())
			{
				_rearmFailLogged = false;
			}
			else if (!_rearmFailLogged)
			{
				_rearmFailLogged = true;
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDO());
			}
		}
	}

	public void ShowPreview(bool on)
	{
		if (_preview != on)
		{
			_preview = on;
			Tick();
		}
	}

	internal static int SensorGapFor(int intervalMs)
	{
		return Math.Max(120, (int)((double)Math.Clamp(intervalMs, 100, 10000) * 0.8));
	}

	private void Tick()
	{
		AgentSettings settings = _settings.Settings;
		RearmHotkeyIfDue();
		bool isGameActive = _gameTracker.IsGameActive;
		int num = CurrentMode(settings);
		bool tabPreview = _preview && num != 0;
		bool flag = ShouldShowHud(num, isGameActive, _preview, _editMode);
		_clockTick.Enabled = flag && (settings.OverlayShowClock || settings.OverlayShowSession);
		FpsMonitorService.LiveSample liveSample = (isGameActive ? _gameTracker.GetFpsLive() : null);
		if (isGameActive && settings.OverlayRtss)
		{
			FpsMonitorService.LiveSample liveSample2 = _rtssFps.Read(_gameTracker.GetActiveGameplayExeNames());
			if (!(liveSample?.Fps).HasValue && (object)liveSample2 != null)
			{
				liveSample = liveSample2;
			}
		}
		else
		{
			_rtssFps.Reset();
		}
		if (isGameActive && (object)liveSample != null)
		{
			FpsMonitorService.LiveSample liveSample3 = liveSample;
			long tickCount = Environment.TickCount64;
			if (tickCount - _lastFpsLog >= 30000 || (liveSample3.Source != _lastFpsSource && tickCount - _lastFpsLog >= 5000))
			{
				_lastFpsLog = tickCount;
				_lastFpsSource = liveSample3.Source;
				LogService.Info(FormattableString.Invariant(FormattableStringFactory.Create(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EDo(), liveSample3.Source, liveSample3.Metric, liveSample3.Quality, liveSample3.SourceProcessId, liveSample3.Fps, liveSample3.FrameMs, liveSample3.Low1Fps)));
			}
		}
		bool flag2 = liveSample?.Fps.HasValue ?? false;
		DesktopRefreshCounter.Enable(flag && !isGameActive);
		bool flag3 = settings.OverlayShowFps || settings.OverlayShowFrameTime || settings.OverlayShowLow1 || settings.OverlayShowSparkline;
		_gameTracker.SetOverlayNeedsFps(flag && isGameActive && flag3);
		if (!flag)
		{
			OverlayWindow window = _window;
			if (window != null && !window.IsDisposed && window.Visible)
			{
				_window.Hide();
			}
			_rtss.Tick(RtssInput(settings, show: false), _window);
			return;
		}
		if (_window == null || _window.IsDisposed)
		{
			OverlayWindow.LogCanvasDpiOnce();
			_window = new OverlayWindow();
			_window.PositionDragged += OnHudDragged;
			_window.ScaleDragged += OnHudScaled;
			_window.LiveMoved += OnHudLiveMoved;
			_window.Touched += TouchEdit;
			_window.ApplyPrefs(settings);
		}
		_window.EditActive = _editMode;
		_window.EditCountdown = (_editMode ? _editLeft : 0);
		_window.SetInteractive(HudInteractive(_editMode, tabPreview, settings.OverlayCustomMode));
		_health.KickOverlaySensors(SensorGapFor(_timer.Interval));
		FpsMonitorService.LiveSample live;
		if (flag2)
		{
			live = liveSample;
		}
		else if (isGameActive)
		{
			bool flag4 = liveSample?.Low1Fps.HasValue ?? false;
			live = new FpsMonitorService.LiveSample(null, null, liveSample?.Low1Fps, flag4 ? liveSample.Sparkline : Array.Empty<float>(), liveSample?.Capturing ?? false, liveSample?.Note);
		}
		else
		{
			live = DesktopLiveSample() ?? (_preview ? FpsMonitorService.LiveSample.Sample() : new FpsMonitorService.LiveSample(null, null, null, Array.Empty<float>(), Capturing: false));
		}
		_window.SetSession(isGameActive ? _gameTracker.ActiveSessionStartedUtc : null);
		_window.UpdateData(live, _health.LastGpuTempC, _health.LastCpuTempC, _health.LastGpuClockMhz, _health.LastGpuLoadPct, _health.LastGpuFanPct, _health.LastGpuVramMb, _health.LastCpuLoadPct, _health.LastGpuMemClockMhz, _health.LastGpuPowerW, _health.LastCpuPowerW, _health.LastCpuClockMhz, _health.LastRamUsedGb, _health.LastGpuHotspotC, _health.LastGpuFanRpm, _health.LastGpuVramTempC, _health.RamTotalGb, _health.LastGpuVoltageV, (float?)_netDown?.Invoke(), (float?)_netUp?.Invoke());
		if (RtssFullTickNow(_window, pulse: false) && _rtss.Tick(RtssInput(settings, isGameActive), _window) && !_editMode)
		{
			if (_window.Visible)
			{
				_window.Hide();
			}
			return;
		}
		if (!_window.Visible)
		{
			_window.ApplyPrefs(settings);
			_window.ShowNoActivate();
		}
		_window.AssertTopMostAndFollowGame();
	}

	private RtssHudBridge.Input RtssInput(AgentSettings s, bool show)
	{
		bool show2 = show;
		IReadOnlyCollection<string> exes = (show ? _gameTracker.GetActiveGameplayExeNames() : ((IReadOnlyCollection<string>)(object)Array.Empty<string>()));
		return RtssInputFor(s, show2, exes, _window);
	}

	internal static RtssHudBridge.Input RtssInputFor(AgentSettings s, bool show, IReadOnlyCollection<string> exes, OverlayWindow? hud)
	{
		if (hud != null && !hud.IsDisposed && (hud.InSizeMove || hud.Resizing))
		{
			return new RtssHudBridge.Input(s.OverlayRtss, show, exes, s.OverlayCorner, Custom: true, new Point(hud.Left, hud.Top));
		}
		bool custom = s.OverlayCustomMode && AgentSettings.OverlayCustomPlacedFor(s.OverlayCustomSet, s.OverlayCustomX, s.OverlayCustomY);
		return new RtssHudBridge.Input(s.OverlayRtss, show, exes, s.OverlayCorner, custom, new Point(s.OverlayCustomX, s.OverlayCustomY));
	}

	internal static bool RtssFullTickNow(OverlayWindow? hud, bool pulse)
	{
		if (hud != null && !hud.IsDisposed)
		{
			if (!hud.Resizing)
			{
				if (pulse)
				{
					return !hud.InSizeMove;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	internal static bool RtssLiveFollow(RtssHudBridge rtss, RtssHudBridge.Input inp, OverlayWindow hud)
	{
		return rtss.Reposition(inp, hud.RtssScale);
	}

	private FpsMonitorService.LiveSample? DesktopLiveSample()
	{
		double? num = DesktopRefreshCounter.SampleHz();
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (!(valueOrDefault < 1.0))
			{
				_deskSpark.Add((float)valueOrDefault);
				if (_deskSpark.Count > 24)
				{
					_deskSpark.RemoveAt(0);
				}
				return new FpsMonitorService.LiveSample(Math.Round(valueOrDefault), Math.Round(1000.0 / valueOrDefault, 1), Math.Round(_deskSpark.Min()), _deskSpark.ToArray(), Capturing: true);
			}
		}
		return null;
	}

	private void OnHudLiveMoved()
	{
		TouchEdit();
		OverlayWindow window = _window;
		if (window != null && !window.IsDisposed)
		{
			RtssLiveFollow(_rtss, RtssInput(_settings.Settings, _gameTracker.IsGameActive), window);
		}
	}

	private void OnHudDragged(int x, int y)
	{
		TouchEdit();
		ApplyHudDrag(_settings.Settings, x, y, LiveHud);
		_settings.Save();
	}

	internal static void ApplyHudDrag(AgentSettings s, int x, int y, IHudPlacementSink? hud)
	{
		s.OverlayCustomX = x;
		s.OverlayCustomY = y;
		s.OverlayCustomMode = true;
		s.OverlayCustomSet = true;
		hud?.AdoptCustomPosition(x, y);
	}

	private void OnHudScaled(float scale)
	{
		TouchEdit();
		ApplyHudScale(_settings.Settings, scale, LiveHud);
		_settings.Save();
	}

	internal static void ApplyHudScale(AgentSettings s, float scale, IHudPlacementSink? hud)
	{
		s.OverlayHudScale = Math.Clamp(scale, 0.6, 2.0);
		s.OverlayCustomMode = true;
		hud?.AdoptCustomMode();
	}

	public void Dispose()
	{
		_timer.Stop();
		_timer.Dispose();
		_clockTick.Stop();
		_clockTick.Dispose();
		DesktopRefreshCounter.Enable(on: false);
		_rtss.Dispose();
		_hotkey.Dispose();
		OverlayWindow window = _window;
		if (window != null && !window.IsDisposed)
		{
			_window.Close();
			_window.Dispose();
		}
	}

	public void SetHotkeysSuspended(bool suspended)
	{
		_hotkey?.SetSuspended(suspended);
	}

	public bool RebindHotkey(uint mod, uint vk)
	{
		_settings.Settings.OverlayHotkeyMod = mod;
		_settings.Settings.OverlayHotkeyVk = vk;
		_settings.Save();
		return _hotkey.Rebind(mod, vk);
	}

	internal static bool ModsMatch(uint want, uint down)
	{
		return (down & 0xF) == (want & 0xF);
	}

	internal static bool HotkeyPress(ref bool held, ref long lastDownMs, long nowMs)
	{
		bool num = held && nowMs - lastDownMs < 1100;
		held = true;
		lastDownMs = nowMs;
		return !num;
	}
}
