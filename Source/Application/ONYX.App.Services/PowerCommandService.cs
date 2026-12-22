using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class PowerCommandService : IDisposable
{
	private const int NormalIntervalMs = 90000;

	private const int IranIntervalMs = 15000;

	private const int GermanyEveryNTicks = 6;

	private const int SlowIntervalMs = 180000;

	private const int SlowestIntervalMs = 300000;

	private const long IranWireIdOffset = 2000000000L;

	private readonly AgentSettingsService _settings;

	private readonly ServerApiClient _api;

	private readonly ServerApiClient? _iran;

	private readonly System.Windows.Forms.Timer _timer;

	private bool _busy;

	private int _generation;

	private bool _running;

	private int _consecutiveFailures;

	private int _tickCount;

	private long _lastHandledCommandId;

	private PowerCommandDto? _deferredCommand;

	private const bool VendorPowerPollEnabled = false;

	public Func<Task<PowerActionResult>>? NetworkRestoreHandler { get; set; }

	public Func<Task<(bool Ok, string Report)>>? NetworkSelfTestHandler { get; set; }

	private int BaseIntervalMs
	{
		get
		{
			if (_iran == null)
			{
				return 90000;
			}
			return 15000;
		}
	}

	public event Action<string>? Notify;

	public event Action? ShutdownStarting;

	private bool Current(int generation)
	{
		if (_running)
		{
			return generation == _generation;
		}
		return false;
	}

	public PowerCommandService(AgentSettingsService settings, ServerApiClient api, ServerApiClient? iran = null)
	{
		_settings = settings;
		_api = api;
		_iran = iran;
		_timer = new System.Windows.Forms.Timer
		{
			Interval = ((iran != null) ? 15000 : 90000)
		};
		_timer.Tick += async delegate
		{
			await PollOnceAsync();
		};
	}

	public void Start()
	{
		_running = true;
		if (!_timer.Enabled)
		{
			_timer.Start();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfA());
		}
	}

	internal void StopPollingForShutdown()
	{
		_timer.Stop();
		_deferredCommand = null;
	}

	public void Stop()
	{
		_running = false;
		_generation++;
		_busy = false;
		_deferredCommand = null;
		if (_timer.Enabled)
		{
			_timer.Stop();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efa());
		}
	}

	private async Task PollOnceAsync()
	{
		if (!_timer.Enabled || !_running)
		{
			return;
		}
		int generation = _generation;
		if (_busy)
		{
			return;
		}
		AgentSettings agentSettings = _settings.Settings;
		string text = _settings.GetDeviceToken();
		if (!agentSettings.IsPaired || string.IsNullOrEmpty(text) || string.IsNullOrEmpty(agentSettings.DeviceUuid))
		{
			return;
		}
		_busy = true;
		try
		{
			PowerPollRequest request = new PowerPollRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfB(), agentSettings.DeviceUuid, text, AppInfo.Version, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture));
			_tickCount++;
			bool flag = _iran == null || _tickCount % 6 == 0;
			ApiResult<PowerPollResponse> apiResult = (flag ? (await _api.PowerPollAsync(request)) : null);
			ApiResult<PowerPollResponse> apiResult2 = apiResult;
			if (!Current(generation))
			{
				return;
			}
			if (_iran != null && (apiResult2 == null || !apiResult2.TransportOk || apiResult2.Data == null || apiResult2.Data.Command == null || apiResult2.Data.Command.CommandId <= 0))
			{
				PowerPollRequest powerPollRequest = IranRequest();
				if ((object)powerPollRequest != null)
				{
					ApiResult<PowerPollResponse> apiResult3 = await _iran.PowerPollAsync(powerPollRequest);
					if (!Current(generation))
					{
						return;
					}
					if (apiResult3.TransportOk)
					{
						PowerPollResponse data = apiResult3.Data;
						if (data != null && data.Ok && data.Command != null && apiResult3.Data.Command.CommandId > 0)
						{
							RegisterSuccess();
							PowerCommandDto command = apiResult3.Data.Command;
							if (command.CommandId != _lastHandledCommandId)
							{
								_lastHandledCommandId = command.CommandId;
								await ExecuteCommandAsync(agentSettings.DeviceUuid, text, command, generation);
							}
							return;
						}
					}
				}
			}
			if (!flag || apiResult2 == null)
			{
				return;
			}
			if (!apiResult2.TransportOk || apiResult2.Data == null)
			{
				RegisterFailure();
				return;
			}
			if (!apiResult2.Data.Ok)
			{
				PowerPollResponse data2 = apiResult2.Data;
				if (data2 != null && data2.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
				{
					AppActions.VerifyPairing?.Invoke();
				}
				RegisterFailure();
				return;
			}
			RegisterSuccess();
			PowerCommandDto command2 = apiResult2.Data.Command;
			if (command2 != null && command2.CommandId > 0 && command2.CommandId != _lastHandledCommandId)
			{
				_lastHandledCommandId = command2.CommandId;
				await ExecuteCommandAsync(agentSettings.DeviceUuid, text, command2, generation);
			}
		}
		catch (Exception ex)
		{
			if (Current(generation))
			{
				LogService.Error(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkk(), ex);
				RegisterFailure();
			}
		}
		finally
		{
			if (Current(generation))
			{
				_busy = false;
			}
		}
	}

	public async Task HandleInlineCommandAsync(PowerCommandDto cmd)
	{
		if (!_timer.Enabled || !_running)
		{
			return;
		}
		int generation = _generation;
		AgentSettings settings = _settings.Settings;
		string deviceToken = _settings.GetDeviceToken();
		if (!settings.IsPaired || string.IsNullOrEmpty(deviceToken) || string.IsNullOrEmpty(settings.DeviceUuid) || cmd == null || cmd.CommandId <= 0)
		{
			return;
		}
		if (_busy)
		{
			_deferredCommand = cmd;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gki());
			defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkJ());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		else
		{
			if (cmd.CommandId == _lastHandledCommandId)
			{
				return;
			}
			_busy = true;
			try
			{
				_lastHandledCommandId = cmd.CommandId;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(47, 1);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gki());
				defaultInterpolatedStringHandler2.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler2.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkj());
				LogService.Info(defaultInterpolatedStringHandler2.ToStringAndClear());
				await ExecuteCommandAsync(settings.DeviceUuid, deviceToken, cmd, generation);
			}
			finally
			{
				if (Current(generation))
				{
					_busy = false;
				}
			}
			if (Current(generation))
			{
				PowerCommandDto powerCommandDto = Interlocked.Exchange(ref _deferredCommand, null);
				if (powerCommandDto != null && powerCommandDto.CommandId != _lastHandledCommandId)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(33, 1);
					defaultInterpolatedStringHandler3.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkK());
					defaultInterpolatedStringHandler3.AppendFormatted(powerCommandDto.CommandId);
					LogService.Info(defaultInterpolatedStringHandler3.ToStringAndClear());
					await HandleInlineCommandAsync(powerCommandDto);
				}
			}
		}
	}

	private async Task ExecuteCommandAsync(string deviceUuid, string token, PowerCommandDto cmd, int generation)
	{
		if (!Current(generation))
		{
			return;
		}
		string type = (cmd.CommandType ?? string.Empty).Trim().ToLowerInvariant();
		string text = type;
		bool flag;
		if (text != null)
		{
			switch (text.Length)
			{
			case 5:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc()))
				{
					break;
				}
				goto IL_019c;
			case 9:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfD()))
				{
					break;
				}
				goto IL_019c;
			case 4:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKv()))
				{
					break;
				}
				goto IL_019c;
			case 8:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ()))
				{
					break;
				}
				goto IL_019c;
			case 7:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu()))
				{
					break;
				}
				goto IL_019c;
			case 11:
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efb()))
				{
					break;
				}
				goto IL_019c;
			case 12:
				{
					if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfC()))
					{
						break;
					}
					goto IL_019c;
				}
				IL_019c:
				flag = true;
				goto IL_01a2;
			}
		}
		flag = false;
		goto IL_01a2;
		IL_01a2:
		if (!flag)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKz() + type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkA());
			await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gka(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkB());
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkC());
		defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
		defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nH());
		defaultInterpolatedStringHandler.AppendFormatted(type);
		LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		this.Notify?.Invoke(NotificationText(type));
		await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkc(), string.Empty, string.Empty);
		if (!Current(generation))
		{
			return;
		}
		if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfC())
		{
			if (NetworkSelfTestHandler != null)
			{
				var (ok, errorMessage) = await NetworkSelfTestHandler();
				await AckAsync(deviceUuid, token, cmd.CommandId, ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkD(), errorMessage);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkE());
				defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				defaultInterpolatedStringHandler.AppendFormatted(ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gke());
			}
			return;
		}
		if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efb())
		{
			PowerActionResult powerActionResult = ((NetworkRestoreHandler != null) ? (await NetworkRestoreHandler()) : new PowerActionResult(Ok: false, InProgress: false, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gke()));
			PowerActionResult powerActionResult2 = powerActionResult;
			PowerActionResult restore2 = powerActionResult2;
			if (restore2.Ok)
			{
				await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erq(), string.Empty, string.Empty);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkf());
				defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkG());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), restore2.ErrorCode, restore2.ErrorMessage);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkf());
				defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oH());
				defaultInterpolatedStringHandler.AppendFormatted(restore2.ErrorCode);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return;
		}
		text = type;
		if ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu()) ? true : false)
		{
			try
			{
				this.ShutdownStarting?.Invoke();
			}
			catch
			{
			}
		}
		if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKv())
		{
			if (Current(generation))
			{
				PowerActionResult restore2 = PowerActionExecutor.Lock();
				await AckAsync(deviceUuid, token, cmd.CommandId, restore2.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erq() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), restore2.ErrorCode, restore2.ErrorMessage);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkg());
				defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Vx());
				defaultInterpolatedStringHandler.AppendFormatted(restore2.Ok ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ur() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.VY());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return;
		}
		text = type;
		PowerActionResult result2;
		if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc()))
		{
			if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfD()))
			{
				if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.pu())
				{
					await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erq(), string.Empty, string.Empty);
					if (Current(generation))
					{
						result2 = ((type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ()) ? PowerActionExecutor.Shutdown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm()) : PowerActionExecutor.Restart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm()));
						if (!result2.Ok)
						{
							await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), result2.ErrorCode, result2.ErrorMessage);
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkH());
							defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oH());
							defaultInterpolatedStringHandler.AppendFormatted(result2.ErrorCode);
							LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						else
						{
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkH());
							defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkh());
							defaultInterpolatedStringHandler.AppendFormatted(type);
							defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
							LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
						}
					}
					return;
				}
				result2 = PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gka(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkB());
			}
			else
			{
				if (!Current(generation))
				{
					return;
				}
				result2 = await PowerActionExecutor.HibernateAsync(3000);
			}
		}
		else
		{
			if (!Current(generation))
			{
				return;
			}
			result2 = await PowerActionExecutor.SleepAsync(3000, delegate(PowerActionResult late)
			{
				if (Current(generation))
				{
					_ = AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), late.ErrorCode, late.ErrorMessage);
				}
			});
		}
		if (Current(generation))
		{
			if (result2.Ok)
			{
				await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erq(), string.Empty, string.Empty);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(17, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkH());
				defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET());
				defaultInterpolatedStringHandler.AppendFormatted(result2.InProgress ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkI() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Erq());
				LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				await AckAsync(deviceUuid, token, cmd.CommandId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), result2.ErrorCode, result2.ErrorMessage);
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkH());
				defaultInterpolatedStringHandler.AppendFormatted(cmd.CommandId);
				defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oH());
				defaultInterpolatedStringHandler.AppendFormatted(result2.ErrorCode);
				LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
	}

	public async Task<PowerActionResult> RunLocalAsync(string type)
	{
		string text = (type ?? string.Empty).Trim().ToLowerInvariant();
		try
		{
			switch (text)
			{
			case "net_selftest":
				if (NetworkSelfTestHandler == null)
				{
					return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gke());
				}
				var (flag, message) = await NetworkSelfTestHandler().ConfigureAwait(continueOnCapturedContext: false);
				return flag ? PowerActionResult.Success() : PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nA(), message);
			case "net_restore":
				if (NetworkRestoreHandler == null)
				{
					return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.km(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkF() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gke());
				}
				return await NetworkRestoreHandler().ConfigureAwait(continueOnCapturedContext: false);
			case "lock":
				return PowerActionExecutor.Lock();
			case "shutdown":
				return PowerActionExecutor.Shutdown(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm());
			case "restart":
				return PowerActionExecutor.Restart(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.BHm());
			case "hibernate":
				return await PowerActionExecutor.HibernateAsync(3000).ConfigureAwait(continueOnCapturedContext: false);
			case "sleep":
				return await PowerActionExecutor.SleepAsync(3000, null).ConfigureAwait(continueOnCapturedContext: false);
			default:
				return PowerActionResult.Fail(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gka(), UiLang.IsEn ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gkb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GkB());
			}
		}
		catch (Exception ex)
		{
			return PowerActionResult.Fail(ex.GetType().Name, ex.Message);
		}
	}

	private PowerPollRequest? IranRequest()
	{
		DeviceTokenStore.Saved saved = DeviceTokenStore.Load();
		if ((object)saved == null || !saved.Complete)
		{
			return null;
		}
		if (string.IsNullOrEmpty(saved.DeviceUuid) || string.IsNullOrEmpty(saved.Token))
		{
			return null;
		}
		return new PowerPollRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfB(), saved.DeviceUuid, saved.Token, AppInfo.Version, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture));
	}

	private async Task AckAsync(string deviceUuid, string token, long commandId, string status, string errorCode, string errorMessage)
	{
		try
		{
			bool num = commandId >= 2000000000 && _iran != null;
			if (num)
			{
				DeviceTokenStore.Saved saved = DeviceTokenStore.Load();
				if ((object)saved != null && saved.Complete && !string.IsNullOrEmpty(saved.DeviceUuid) && !string.IsNullOrEmpty(saved.Token))
				{
					deviceUuid = saved.DeviceUuid;
					token = saved.Token;
				}
			}
			PowerAckRequest request = new PowerAckRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.xI(), deviceUuid, token, commandId, status, errorCode ?? string.Empty, errorMessage ?? string.Empty, DateTime.UtcNow.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.zs(), CultureInfo.InvariantCulture));
			await (num ? _iran : _api).PowerAckAsync(request);
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GKZ() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private static string NotificationText(string type)
	{
		if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efb()))
		{
			if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfC()))
			{
				if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efc()))
				{
					if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfD()))
					{
						if (!(type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cKv()))
						{
							if (type == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aNZ())
							{
								return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfG();
							}
							return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efg();
						}
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eff();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfF();
				}
				return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efe();
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfE();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Efd();
	}

	private void RegisterSuccess()
	{
		_consecutiveFailures = 0;
		SetInterval(BaseIntervalMs);
	}

	private void RegisterFailure()
	{
		_consecutiveFailures++;
		if (_consecutiveFailures >= 6)
		{
			SetInterval(300000);
		}
		else if (_consecutiveFailures >= 3)
		{
			SetInterval(180000);
		}
	}

	private void SetInterval(int ms)
	{
		if (_timer.Interval != ms)
		{
			_timer.Interval = ms;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EfH());
			defaultInterpolatedStringHandler.AppendFormatted(ms / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bV());
			LogService.Info(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	public void Dispose()
	{
		Stop();
		_timer.Dispose();
	}
}
