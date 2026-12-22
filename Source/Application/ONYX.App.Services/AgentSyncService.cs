using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ONYX.App.Models;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services;

public sealed class AgentSyncService : IDisposable
{
	private const int DefaultIntervalMs = 3000;

	private const int MinIntervalMs = 2000;

	private const int MaxIntervalMs = 60000;

	private const int JitterMs = 700;

	private readonly AgentSettingsService _settings;

	private readonly ServerApiClient _api;

	private readonly PowerCommandService _power;

	private readonly GamingDiscoveryService _discovery;

	private readonly GameTrackerService _gameTracker;

	private readonly Timer _timer;

	private readonly Random _rng = new Random();

	private bool _busy;

	private int _generation;

	private int _consecutiveFailures;

	private int _baseIntervalMs = 3000;

	private long _powerRev = -1L;

	private long _gamingRev = -1L;

	private long _networkRev = -1L;

	private long _configRev = -1L;

	public NetworkEnforcementService? Enforcement { get; set; }

	public HealthMonitorService? HealthMonitor { get; set; }

	public event Action? Recovered;

	public AgentSyncService(AgentSettingsService settings, ServerApiClient api, PowerCommandService power, GamingDiscoveryService discovery, GameTrackerService gameTracker)
	{
		_settings = settings;
		_api = api;
		_power = power;
		_discovery = discovery;
		_gameTracker = gameTracker;
		_timer = new Timer
		{
			Interval = 3000
		};
		_timer.Tick += async delegate
		{
			await TickAsync();
		};
	}

	public void Start()
	{
		if (!_timer.Enabled)
		{
			_timer.Start();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmE());
		}
	}

	public void Stop()
	{
		_generation++;
		_busy = false;
		if (_timer.Enabled)
		{
			_timer.Stop();
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dme());
		}
	}

	private async Task TickAsync()
	{
		if (!_timer.Enabled)
		{
			return;
		}
		int generation = _generation;
		if (_busy)
		{
			return;
		}
		AgentSettings settings = _settings.Settings;
		string deviceToken = _settings.GetDeviceToken();
		if (!settings.IsPaired || string.IsNullOrEmpty(deviceToken) || string.IsNullOrEmpty(settings.DeviceUuid))
		{
			return;
		}
		_busy = true;
		try
		{
			GamingStateDto gamingState = _gameTracker.GamingState;
			AgentTickRequest request = new AgentTickRequest(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsB(), settings.DeviceUuid, deviceToken, AppInfo.Version, _powerRev, _gamingRev, _networkRev, _configRev, 1, (_gameTracker.ActiveServerSessionId > 0) ? 1 : 0, (gamingState != null && gamingState.Enabled == 1) ? 1 : 0, (gamingState?.EnforcementScope == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.drI()) ? 1 : 0, (Enforcement?.HelperAvailableCached ?? false) ? 1 : 0, (Enforcement?.ResolvedCapability.GetValueOrDefault() ?? false) ? 1 : 0);
			ApiResult<AgentTickResponse> apiResult = await _api.AgentTickAsync(request);
			if (generation != _generation || !_timer.Enabled)
			{
				return;
			}
			if (!apiResult.TransportOk || apiResult.Data == null || !apiResult.Data.Ok)
			{
				AgentTickResponse data = apiResult.Data;
				if (data != null && data.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.tP())
				{
					AppActions.VerifyPairing?.Invoke();
				}
				RegisterFailure();
				return;
			}
			RegisterSuccess(apiResult.Data.NextPollSeconds);
			AgentTickResponse d = apiResult.Data;
			List<string> list = d.ChangedParts ?? new List<string>();
			if (d.Changed && list.Count > 0)
			{
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsb() + string.Join(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JG(), list));
			}
			_powerRev = d.PowerRev;
			if (d.PowerCommand != null)
			{
				await _power.HandleInlineCommandAsync(d.PowerCommand);
				if (generation != _generation || !_timer.Enabled)
				{
					return;
				}
			}
			_gamingRev = d.GamingRev;
			_networkRev = d.NetworkRev;
			_configRev = d.ConfigRev;
		}
		catch (Exception ex)
		{
			if (generation == _generation && _timer.Enabled)
			{
				LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fsC() + ex.Message);
				RegisterFailure();
			}
		}
		finally
		{
			if (generation == _generation && _timer.Enabled)
			{
				_busy = false;
				ApplyNextInterval();
			}
		}
	}

	private void RegisterSuccess(int serverNextPollSeconds)
	{
		bool num = _consecutiveFailures > 0;
		_consecutiveFailures = 0;
		int value = ((serverNextPollSeconds > 0) ? (serverNextPollSeconds * 1000) : 3000);
		_baseIntervalMs = Math.Clamp(value, 2000, 60000);
		if (!num)
		{
			return;
		}
		LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmF());
		try
		{
			this.Recovered?.Invoke();
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmf() + ex.Message);
		}
	}

	private void RegisterFailure()
	{
		_consecutiveFailures++;
		int consecutiveFailures = _consecutiveFailures;
		int num = ((consecutiveFailures < 5) ? ((consecutiveFailures < 3) ? _baseIntervalMs : 10000) : ((consecutiveFailures < 8) ? 30000 : 60000));
		int num2 = num;
		if (num2 != _baseIntervalMs)
		{
			_baseIntervalMs = num2;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 2);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DmG());
			defaultInterpolatedStringHandler.AppendFormatted(num2 / 1000);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dmg());
			defaultInterpolatedStringHandler.AppendFormatted(_consecutiveFailures);
			defaultInterpolatedStringHandler.AppendLiteral(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			LogService.Warn(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private void ApplyNextInterval()
	{
		int num = _rng.Next(-700, 701);
		_timer.Interval = Math.Max(1000, _baseIntervalMs + num);
	}

	public void Dispose()
	{
		Stop();
		_timer.Dispose();
	}
}
