using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Forms.Controls;
using ONYX.App.Forms.Theme;
using ONYX.App.Models;
using ONYX.App.Services;
using QRCoder;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Forms;

public sealed class RegistrationForm : Form
{
	private enum PairState
	{
		Waiting,
		Claimed,
		Done
	}

	private sealed class LiveAccountApi : AccountLoginFlow.IAccountApi
	{
		[CompilerGenerated]
		private ServerApiClient _003Capi_003EP;

		public LiveAccountApi(ServerApiClient api)
		{
			_003Capi_003EP = api;
		}

		public Task<ApiResult<AccountLoginStartResponse>> StartAsync(AccountLoginStartRequest r)
		{
			return _003Capi_003EP.AccountLoginStartAsync(r);
		}

		public Task<ApiResult<AccountStateResponse>> PasswordAsync(AccountLoginPasswordRequest r)
		{
			return _003Capi_003EP.AccountLoginPasswordAsync(r);
		}

		public Task<ApiResult<AccountStateResponse>> VerifyAsync(AccountLoginVerifyRequest r)
		{
			return _003Capi_003EP.AccountLoginVerifyAsync(r);
		}

		public Task<ApiResult<AccountStateResponse>> NameAsync(AccountSignupNameRequest r)
		{
			return _003Capi_003EP.AccountSignupNameAsync(r);
		}

		public Task<ApiResult<AccountStateResponse>> MethodAsync(AccountSignupMethodRequest r)
		{
			return _003Capi_003EP.AccountSignupMethodAsync(r);
		}

		public Task<ApiResult<AccountStateResponse>> SetPasswordAsync(AccountSignupPasswordRequest r)
		{
			return _003Capi_003EP.AccountSignupPasswordAsync(r);
		}

	}

	private const string ToneError = "error";

	private const string ToneSuccess = "success";

	private const string ToneInfo = "info";

	private const int DesignW = 470;

	private const int DesignHDefault = 480;

	private readonly AppConfig _config;

	private readonly AgentSettingsService _settings;

	private readonly ServerApiClient _api;

	private readonly HardwareInfoService _hardware;

	private readonly StartupService _startup;

	private readonly AppWebHost _web = new AppWebHost
	{
		Dock = DockStyle.Fill,
		StartPage = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoD()
	};

	private readonly Timer _pollTimer = new Timer();

	private readonly Timer _ttlTimer = new Timer();

	private readonly Timer _resizeTimer = new Timer();

	private readonly Timer _resendTimer = new Timer();

	private PairState _state;

	private bool _allowClose;

	private bool _busy;

	private bool _polling;

	private bool _starting;

	private bool _retryMode;

	private bool _webReady;

	private bool _firstSize = true;

	private string _code = string.Empty;

	private string _deepLink = string.Empty;

	private string _qrDataUri = string.Empty;

	private long _expiresAtUtc;

	private int _ttlLeft = -1;

	private string _waitTone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();

	private string _waitText = string.Empty;

	private string _statusText = string.Empty;

	private string _statusTone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp();

	private string _accName = string.Empty;

	private string _accUser = string.Empty;

	private int _designH = 480;

	private double _designScale;

	private int _targetHeight;

	private const int WM_NCCALCSIZE = 131;

	private const int WM_NCLBUTTONDOWN = 161;

	private const int HTCAPTION = 2;

	private const int WM_SYSCOMMAND = 274;

	private const int SC_MINIMIZE = 61472;

	private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

	private const int DWMWCP_ROUND = 2;

	private AccountLoginFlow? _login;

	private bool _forceLangStep;

	private const bool LangStepEnabled = false;

	private double LayoutScale
	{
		get
		{
			if (!(_designScale > 0.0))
			{
				return DpiScale;
			}
			return _designScale;
		}
	}

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.Style |= 13238272;
			return createParams;
		}
	}

	private double DpiScale => (double)base.DeviceDpi / 96.0;

	internal static int DesignWidthCss => 470;

	public Func<bool>? CanBeginAccountLogin { get; set; }

	private AccountLoginFlow Login => _login ?? (_login = new AccountLoginFlow(new LiveAccountApi(ApiClients.Account ?? new AccountApiClient(_config.EffectiveAccountApiUrl)), delegate
	{
		HardwareInfo hardwareInfo = _hardware.Collect();
		return new AccountLoginFlow.DeviceIdentity(MachineProfilePaths.Current.LoginDeviceUuid(_settings.Settings.DeviceUuid), Environment.MachineName, hardwareInfo.CpuModel ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), hardwareInfo.GpuModel ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), hardwareInfo.WindowsVersion ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), AppInfo.Version);
	}, delegate(DeviceTokenStore.Saved saved)
	{
		if (!base.IsDisposed)
		{
			Func<bool> canBeginAccountLogin = CanBeginAccountLogin;
			if (canBeginAccountLogin == null || canBeginAccountLogin())
			{
				return DeviceTokenStore.Save(saved);
			}
		}
		return false;
	}));

	public event EventHandler? PairingSucceeded;

	public event EventHandler? HiddenToTray;

	public event EventHandler? PairingFlowFinished;

	public RegistrationForm(AppConfig config, AgentSettingsService settings, ServerApiClient api, HardwareInfoService hardware, StartupService startup, string? initialNotice = null)
	{
		_config = config;
		_settings = settings;
		_api = api;
		_hardware = hardware;
		_startup = startup;
		BuildUi();
		_pollTimer.Interval = 2000;
		_pollTimer.Tick += async delegate
		{
			await PollTickAsync();
		};
		_ttlTimer.Interval = 1000;
		_ttlTimer.Tick += delegate
		{
			TtlTick();
		};
		_resizeTimer.Interval = 15;
		_resizeTimer.Tick += delegate
		{
			ResizeStep();
		};
		_resendTimer.Interval = 1000;
		_resendTimer.Tick += delegate
		{
			ResendTick();
		};
		if (!string.IsNullOrWhiteSpace(initialNotice))
		{
			SetStatus(initialNotice, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp());
		}
		else if (!_config.IsUrlConfigured)
		{
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eod(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My());
		}
	}

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint h, int attr, ref int val, int size);

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 131 && m.WParam != IntPtr.Zero)
		{
			m.Result = IntPtr.Zero;
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		try
		{
			int val = 2;
			DwmSetWindowAttribute(base.Handle, 33, ref val, 4);
		}
		catch
		{
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ApplyDesignSize(instant: true);
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		base.Location = new Point(workingArea.X + (workingArea.Width - base.Width) / 2, workingArea.Y + (workingArea.Height - base.Height) / 2);
	}

	protected override void OnDpiChanged(DpiChangedEventArgs e)
	{
		base.OnDpiChanged(e);
		if (_designScale > 0.0 && e.DeviceDpiOld > 0)
		{
			_designScale *= (double)e.DeviceDpiNew / (double)e.DeviceDpiOld;
		}
		ApplyDesignSize(instant: true);
	}

	private void ApplyDesignSize(bool instant)
	{
		Size size = ScaledSize(470, _designH, LayoutScale);
		if (base.Width != size.Width)
		{
			base.Size = new Size(size.Width, base.Height);
		}
		SetTargetHeight(size.Height, instant);
	}

	private void ApplyPageScale(string? key, int cssH)
	{
		double? num = ParsePageScale(key);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (!(Math.Abs(valueOrDefault - _designScale) <= 0.0005))
			{
				_designScale = valueOrDefault;
				Rectangle workingArea = Screen.FromControl(this).WorkingArea;
				Size size = ScaledSize(470, cssH, valueOrDefault);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 8);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoE());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.uN(), CultureInfo.InvariantCulture));
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoe());
				defaultInterpolatedStringHandler.AppendFormatted(base.DeviceDpi);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoF());
				defaultInterpolatedStringHandler.AppendFormatted(470);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(cssH);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eof());
				defaultInterpolatedStringHandler.AppendFormatted(size.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(size.Height);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoG());
				defaultInterpolatedStringHandler.AppendFormatted(workingArea.Width);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ua());
				defaultInterpolatedStringHandler.AppendFormatted(workingArea.Height);
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	internal static double? ParsePageScale(string? key)
	{
		if (!double.TryParse(key, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result >= 0.5) || !(result <= 6.0))
		{
			return null;
		}
		return result;
	}

	internal static Size ScaledSize(int cssW, int cssH, double scale)
	{
		return new Size((int)Math.Ceiling((double)cssW * scale), (int)Math.Ceiling((double)cssH * scale));
	}

	private void BuildUi()
	{
		Text = AppInfo.DisplayName;
		base.FormBorderStyle = FormBorderStyle.None;
		base.MaximizeBox = false;
		base.MinimizeBox = true;
		base.StartPosition = FormStartPosition.CenterScreen;
		RightToLeft = RightToLeft.Yes;
		RightToLeftLayout = false;
		BackColor = GcColors.Base;
		base.ShowInTaskbar = true;
		base.ClientSize = new Size(470, 480);
		_web.Ready += OnWebReady;
		_web.ActionReceived += OnWebAction;
		_web.InitError += delegate(string msg)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYa() + msg);
		};
		base.Controls.Add(_web);
		try
		{
			base.Icon = AppIconProvider.Load();
		}
		catch
		{
		}
	}

	private bool LangStepNow(string view)
	{
		return false;
	}

	private void PushLogin()
	{
		AccountLoginFlow.View state = Login.State;
		string obj = (LangStepNow(state.ViewName) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCY() : state.ViewName);
		string view = obj;
		string phone = state.Phone;
		int codeLen = state.CodeLen;
		int resendIn = state.ResendIn;
		bool uncertain = state.Uncertain;
		bool busy = state.Busy;
		string error = state.Error;
		string callName = state.CallName;
		string statusText = _statusText;
		string lang = ((!InstallationIdentity.Current.IsGlobal) ? ((InstallationIdentity.Current.Edition == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cc()) ? UiLang.Code : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rm()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.rN());
		PushPartial(new
		{
			view = view,
			langBack = false,
			phone = phone,
			codeLen = codeLen,
			resendIn = resendIn,
			uncertain = uncertain,
			busy = busy,
			error = error,
			callName = callName,
			notice = statusText,
			lang = lang,
			edition = InstallationIdentity.Current.Edition
		});
		if (obj != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCY())
		{
			_statusText = string.Empty;
		}
		SyncResendTimer();
	}

	private void ResendTick()
	{
		AccountLoginFlow.View state = Login.State;
		if (state.ViewName != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd() || state.ResendIn <= 0)
		{
			_resendTimer.Stop();
			return;
		}
		state.ResendIn--;
		PushPartial(new
		{
			resendIn = state.ResendIn
		});
		if (state.ResendIn <= 0)
		{
			_resendTimer.Stop();
		}
	}

	private void SyncResendTimer()
	{
		AccountLoginFlow.View state = Login.State;
		bool flag = state.ViewName == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yd() && state.ResendIn > 0;
		if (flag && !_resendTimer.Enabled)
		{
			_resendTimer.Start();
		}
		else if (!flag && _resendTimer.Enabled)
		{
			_resendTimer.Stop();
		}
	}

	private async void OnLoginAction(string key, JsonElement value)
	{
		if (base.IsDisposed)
		{
			return;
		}
		Func<bool> canBeginAccountLogin = CanBeginAccountLogin;
		if (canBeginAccountLogin != null && !canBeginAccountLogin())
		{
			PushPartial(new
			{
				busy = false,
				error = (UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYE() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYd())
			});
			return;
		}
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYe())
		{
			_forceLangStep = true;
			PushLogin();
			return;
		}
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCY())
		{
			string text = InstallationIdentity.Current.ResolveLanguage((value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
			_forceLangStep = false;
			_settings.Settings.UiLanguage = text;
			_settings.Settings.UiLanguageAsked = true;
			_settings.Save();
			UiLang.Set(text);
			UiLang.Remember(text);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYF() + text);
			PushLogin();
			return;
		}
		string text2 = ((value.ValueKind == JsonValueKind.String) ? value.GetString() : null);
		string first = null;
		string last = null;
		if (value.ValueKind == JsonValueKind.Object)
		{
			if (value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iu(), out var value2))
			{
				first = value2.GetString();
			}
			if (value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYf(), out var value3))
			{
				last = value3.GetString();
			}
			if (value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYG(), out var value4))
			{
				first = value4.GetString();
			}
			if (value.TryGetProperty(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dyF(), out var value5))
			{
				last = value5.GetString();
			}
		}
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yM())
		{
			DeviceTokenStore.Saved saved = DeviceTokenStore.Load();
			if ((object)saved == null)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYg());
				PushPartial(new
				{
					busy = false,
					error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYH()
				});
				return;
			}
			DeviceTokenStore.Save(saved with
			{
				Complete = true
			});
			if (!_settings.Settings.AccountEverLoggedIn)
			{
				_settings.Settings.AccountEverLoggedIn = true;
				_settings.Save();
			}
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYh());
			_allowClose = true;
			this.PairingSucceeded?.Invoke(this, EventArgs.Empty);
			Hide();
			this.PairingFlowFinished?.Invoke(this, EventArgs.Empty);
			base.DialogResult = DialogResult.OK;
			Close();
			return;
		}
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYI())
		{
			try
			{
				Process.Start(new ProcessStartInfo(InstallationIdentity.Current.IsGlobal ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYj() : (ReleaseIdentity.Current.IsRegional ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYJ() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYi()))
				{
					UseShellExecute = true
				});
				return;
			}
			catch (Exception ex)
			{
				LogService.WarnException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYK(), ex);
				return;
			}
		}
		if (key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYk())
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYL() + (text2 ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYl()));
			return;
		}
		PushPartial(new
		{
			busy = true,
			error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()
		});
		try
		{
			await Login.HandleAsync(key, text2, first, last).ConfigureAwait(continueOnCapturedContext: true);
		}
		catch (Exception ex2)
		{
			LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYM(), ex2);
			PushPartial(new
			{
				busy = false,
				error = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DlR()
			});
			return;
		}
		if (!base.IsDisposed)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYm());
			defaultInterpolatedStringHandler.AppendFormatted(key);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYN());
			defaultInterpolatedStringHandler.AppendFormatted(Login.State.ViewName);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ayj());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear() + ((Login.State.Error.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYn() + Login.State.Error) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()));
			PushLogin();
		}
	}

	private void OnWebReady()
	{
		_webReady = true;
		_firstSize = true;
		PushLogin();
	}

	private void PushAll()
	{
	}

	private void PushPartial(object patch)
	{
		if (_webReady)
		{
			_web.PushState(patch);
		}
	}

	private void OnWebAction(GamingWebAction m)
	{
		if (base.IsDisposed)
		{
			return;
		}
		string action = m.Action;
		if (action == null)
		{
			return;
		}
		switch (action.Length)
		{
		case 2:
			switch (action[0])
			{
			case 'l':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.edu())
				{
					OnLoginAction(m.Key ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), m.Value);
				}
				break;
			case 'g':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eog())
				{
					Hide();
					this.PairingFlowFinished?.Invoke(this, EventArgs.Empty);
				}
				break;
			}
			break;
		case 8:
			switch (action[0])
			{
			case 'i':
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eCx()))
				{
					break;
				}
				try
				{
					if (m.Value.ValueKind != JsonValueKind.Array)
					{
						break;
					}
					foreach (JsonElement item in m.Value.EnumerateArray())
					{
						if (item.ValueKind == JsonValueKind.String)
						{
							UiLang.NoteMiss(item.GetString());
						}
					}
					break;
				}
				catch (InvalidOperationException)
				{
					break;
				}
			case 't':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm())
				{
					OnTelegramClick();
				}
				break;
			}
			break;
		case 4:
			switch (action[0])
			{
			case 'd':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebt())
				{
					ReleaseCapture();
					SendMessage(base.Handle, 161, 2, 0);
				}
				break;
			case 's':
			{
				if (!(action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eJa()))
				{
					break;
				}
				int? valueInt = m.ValueInt;
				if (valueInt.HasValue)
				{
					int valueOrDefault = valueInt.GetValueOrDefault();
					if (valueOrDefault > 100 && valueOrDefault < 4000)
					{
						_designH = valueOrDefault;
						ApplyPageScale(m.Key, valueOrDefault);
						ApplyDesignSize(_firstSize || !base.Visible);
						_firstSize = false;
					}
				}
				break;
			}
			case 'c':
				if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.SO())
				{
					OnCopyCode();
				}
				break;
			}
			break;
		case 3:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.caF())
			{
				if (m.Key == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dMO())
				{
					SendMessage(base.Handle, 274, 61472, 0);
				}
				else
				{
					Close();
				}
			}
			break;
		case 7:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eKn())
			{
				_ = OnConfirmAsync();
			}
			break;
		case 6:
			if (action == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoH())
			{
				_ = OnRejectAsync();
			}
			break;
		case 5:
			break;
		}
	}

	private void SetTargetHeight(int height, bool instant)
	{
		_targetHeight = height;
		if (instant || !base.Visible)
		{
			_resizeTimer.Stop();
			if (base.Height != height)
			{
				base.Size = new Size(base.Width, height);
			}
		}
		else if (!_resizeTimer.Enabled)
		{
			_resizeTimer.Start();
		}
	}

	private void ResizeStep()
	{
		int height = base.Height;
		int value = _targetHeight - height;
		if (Math.Abs(value) <= 2)
		{
			base.Size = new Size(base.Width, _targetHeight);
			_resizeTimer.Stop();
		}
		else
		{
			base.Size = new Size(base.Width, height + Math.Sign(value) * Math.Max(2, Math.Abs(value) / 5));
		}
	}

	private void ApplyState(PairState state)
	{
		_state = state;
		PushAll();
	}

	private async Task StartClaimAsync()
	{
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYo());
		await Task.CompletedTask;
	}

	private static string TransportMessage<T>(ApiResult<T> r) where T : class
	{
		return r.FailKind switch
		{
			ApiFailKind.NotConfigured => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoh(), 
			ApiFailKind.NoRoute => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoI(), 
			ApiFailKind.Dns => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoi(), 
			ApiFailKind.Proxy => string.IsNullOrWhiteSpace(r.FailDetail) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoK() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoJ() + r.FailDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoj()), 
			ApiFailKind.Tls => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eok(), 
			ApiFailKind.TlsBlocked => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoL(), 
			ApiFailKind.Timeout => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eol(), 
			ApiFailKind.BadResponse => string.IsNullOrWhiteSpace(r.FailDetail) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoN() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoM() + r.FailDetail + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eom()), 
			_ => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eon(), 
		};
	}

	private void EnterRetryMode(string message)
	{
		StopFlowTimers();
		_retryMode = true;
		_code = string.Empty;
		_deepLink = string.Empty;
		_qrDataUri = string.Empty;
		_ttlLeft = -1;
		SetWait(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny(), message);
	}

	private void TtlTick()
	{
		long num = _expiresAtUtc - DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		if (num <= 0)
		{
			EnterRetryMode(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoO());
			return;
		}
		_ttlLeft = (int)num;
		PushPartial(new
		{
			ttl = _ttlLeft
		});
	}

	private async Task PollTickAsync()
	{
		if (_polling || _state != 0 || _code.Length == 0 || !base.Visible)
		{
			return;
		}
		_polling = true;
		try
		{
			ClaimCodeRequest request = new ClaimCodeRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ZX(), _settings.Settings.DeviceUuid, _code, SafeMachineName(), AppInfo.Version);
			ApiResult<ClaimStatusResponse> apiResult = await _api.ClaimStatusAsync(request);
			if (!apiResult.TransportOk || apiResult.Data == null)
			{
				return;
			}
			string status = apiResult.Data.Status;
			if (!(status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EpT()))
			{
				if (status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ept() || status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Duj() || status == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ENR())
				{
					EnterRetryMode(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYO());
				}
				return;
			}
			StopFlowTimers();
			ClaimAccount account = apiResult.Data.Account;
			string text = ((account == null) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : (account.FirstName + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + account.LastName)).Trim();
			if (text.Length == 0)
			{
				text = (string.IsNullOrWhiteSpace(account?.Username) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNf() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BZn() + account.Username));
			}
			_accName = text;
			_accUser = account?.Username ?? string.Empty;
			ApplyState(PairState.Claimed);
		}
		finally
		{
			_polling = false;
		}
	}

	private void OnTelegramClick()
	{
		if (_retryMode)
		{
			_ = StartClaimAsync();
		}
		else if (_deepLink.Length != 0)
		{
			try
			{
				Process.Start(new ProcessStartInfo(_deepLink)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoo(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My());
			}
		}
	}

	private void OnCopyCode()
	{
		if (_code.Length == 0)
		{
			return;
		}
		try
		{
			Clipboard.SetText(_code);
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoP(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH());
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eop() + ex.Message);
			SetStatus(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoQ(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My());
		}
	}

	private async Task OnConfirmAsync()
	{
		if (base.IsDisposed)
		{
			return;
		}
		Func<bool> canBeginAccountLogin = CanBeginAccountLogin;
		if ((canBeginAccountLogin != null && !canBeginAccountLogin()) || _busy)
		{
			return;
		}
		_busy = true;
		SetStatus(string.Empty, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp());
		try
		{
			string uuid = _settings.Settings.DeviceUuid;
			ClaimCodeRequest request = new ClaimCodeRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DqS(), uuid, _code, SafeMachineName(), AppInfo.Version);
			ApiResult<ClaimConfirmResponse> apiResult = await _api.ClaimConfirmAsync(request);
			if (base.IsDisposed)
			{
				return;
			}
			if (!apiResult.TransportOk || apiResult.Data == null)
			{
				SetStatus(TransportMessage(apiResult), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My());
				return;
			}
			ClaimConfirmResponse data = apiResult.Data;
			if (!data.Ok || string.IsNullOrWhiteSpace(data.DeviceToken) || data.TelegramId <= 0)
			{
				string error = data.Error;
				string text = ((error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPm()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYB() : ((error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EPr()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYb() : ((!(error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.yq())) ? (string.IsNullOrWhiteSpace(data.Message) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYc() : data.Message) : ((!string.IsNullOrWhiteSpace(data.Message)) ? data.Message : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYC()))));
				string msg = text;
				_state = PairState.Waiting;
				PushAll();
				await StartClaimAsync();
				SetStatus(msg, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My());
				return;
			}
			_settings.SetPaired(data.TelegramId, data.DeviceToken);
			_settings.MarkTelegramContact();
			HardwareInfo hardwareInfo = await Task.Run(() => _hardware.Collect()).ConfigureAwait(continueOnCapturedContext: true);
			if (base.IsDisposed)
			{
				return;
			}
			SubmitSpecsRequest request2 = new SubmitSpecsRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.sy(), uuid, _settings.GetDeviceToken(), hardwareInfo.CpuModel, hardwareInfo.GpuModel, hardwareInfo.WindowsVersion, AppInfo.Version, hardwareInfo.MotherboardSummary, hardwareInfo.BiosSummary, hardwareInfo.RamSummary, hardwareInfo.StorageSummary, _hardware.ToJson(hardwareInfo));
			ApiResult<SimpleResponse> apiResult2 = await _api.SubmitSpecsAsync(request2);
			if (!base.IsDisposed)
			{
				bool flag = apiResult2.TransportOk && (apiResult2.Data?.Ok ?? false);
				_settings.SetSpecsSubmitted(flag);
				if (flag)
				{
					_settings.MarkTelegramContact();
				}
				if (_settings.Settings.AutoStartEnabled)
				{
					_startup.EnsureStartup();
				}
				this.PairingSucceeded?.Invoke(this, EventArgs.Empty);
				_statusText = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GYD();
				_statusTone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ebH();
				_state = PairState.Done;
				PushAll();
			}
		}
		finally
		{
			_busy = false;
			PushPartial(new
			{
				busy = false
			});
		}
	}

	private async Task OnRejectAsync()
	{
		if (!_busy)
		{
			_busy = true;
			PushPartial(new
			{
				busy = true
			});
			try
			{
				ClaimCodeRequest request = new ClaimCodeRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dqs(), _settings.Settings.DeviceUuid, _code, SafeMachineName(), AppInfo.Version);
				await _api.ClaimRejectAsync(request);
			}
			finally
			{
				_busy = false;
			}
			_state = PairState.Waiting;
			PushAll();
			await StartClaimAsync();
		}
	}

	private void StopFlowTimers()
	{
		_pollTimer.Stop();
		_ttlTimer.Stop();
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);
		if (!base.Visible)
		{
			StopFlowTimers();
		}
		else if (_state == PairState.Waiting && !_retryMode)
		{
			if (((_code.Length == 0) ? 0 : (_expiresAtUtc - DateTimeOffset.UtcNow.ToUnixTimeSeconds())) > 5)
			{
				TtlTick();
				_ttlTimer.Start();
				_pollTimer.Start();
			}
			else
			{
				_ = StartClaimAsync();
			}
		}
	}

	private static string SafeMachineName()
	{
		try
		{
			return Environment.MachineName;
		}
		catch
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eNG();
		}
	}

	private void SetStatus(string text, string tone)
	{
		_statusText = text ?? string.Empty;
		_statusTone = tone;
		PushAll();
	}

	private void SetWait(string tone, string text)
	{
		_waitTone = tone;
		_waitText = text ?? string.Empty;
		PushAll();
	}

	private static string? MakeQrDataUri(string link)
	{
		if (string.IsNullOrWhiteSpace(link))
		{
			return null;
		}
		try
		{
			using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
			using QRCodeData data = qRCodeGenerator.CreateQrCode(link, QRCodeGenerator.ECCLevel.M);
			byte[] graphic = new PngByteQRCode(data).GetGraphic(10, new byte[4] { 0, 0, 0, 255 }, new byte[4] { 255, 255, 255, 255 }, drawQuietZones: false);
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bDq() + Convert.ToBase64String(graphic);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.eoq() + ex.Message);
			return null;
		}
	}

	public void PrepareForRegistration(string? notice)
	{
		StopFlowTimers();
		_code = string.Empty;
		_deepLink = string.Empty;
		_qrDataUri = string.Empty;
		_ttlLeft = -1;
		_retryMode = false;
		_accName = string.Empty;
		_accUser = string.Empty;
		_waitTone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ny();
		_waitText = string.Empty;
		_state = PairState.Waiting;
		_statusText = (string.IsNullOrWhiteSpace(notice) ? string.Empty : notice);
		_statusTone = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp();
		PushAll();
		if (base.Visible)
		{
			_ = StartClaimAsync();
		}
	}

	private void HideToTray()
	{
		Hide();
		this.HiddenToTray?.Invoke(this, EventArgs.Empty);
	}

	public void AllowRealClose()
	{
		_allowClose = true;
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (!_allowClose && e.CloseReason == CloseReason.UserClosing)
		{
			e.Cancel = true;
			HideToTray();
		}
		else
		{
			base.OnFormClosing(e);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_pollTimer.Dispose();
			_ttlTimer.Dispose();
			_resizeTimer.Dispose();
			_resendTimer.Dispose();
		}
		base.Dispose(disposing);
	}
}
