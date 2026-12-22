using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ONYX.App.Models;
using ONYX.Rgb;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.App.Services.Lighting;

public sealed class RgbLcdSysFeeder : IDisposable
{
	public sealed class Options
	{
		public Func<AgentSettings> Settings { get; init; } = () => new AgentSettings();


		public Func<bool> Allowed { get; init; } = () => false;


		public Func<LcdSensors> Sensors { get; init; } = () => new LcdSensors(null, null, null, null, null, null, null, null, null, null, null, 0f);


		public Func<RgbLcdRequestDto, Task<NetworkHelperClient.RgbLcdReply>> Send { get; init; } = (RgbLcdRequestDto _) => Task.FromResult(new NetworkHelperClient.RgbLcdReply(Reached: false, Ok: false, OldHelper: false, null, null));


		public int PeriodMs { get; init; } = 3000;


		public LcdStreamStore? Store { get; init; }

		public RgbLcdBridge? Bridge { get; init; }

		public Func<long> Now { get; init; } = () => Environment.TickCount64;


		public int KeepEveryMs { get; init; } = 30000;

	}

	private readonly Options _o;

	private Timer? _timer;

	private int _ticking;

	private volatile bool _active;

	private volatile string? _err;

	private volatile List<RgbLcdSysItemDto> _live = new List<RgbLcdSysItemDto>();

	private volatile LcdSensors? _sensors;

	private volatile string? _family;

	private long? _keptAt;

	private long? _restoredAt;

	private bool _stopped;

	private bool _fast;

	private volatile string? _dcKind;

	private volatile bool _lc3Engaged;

	private int _lc3StopId;

	private int _disposed;

	private long _generation;

	public const int DcPeriodMs = 1000;

	public const int DcRotateMs = 5000;

	public static RgbLcdSysFeeder? Shared { get; private set; }

	public bool Active => _active;

	public string? LastError => _err;

	public IReadOnlyList<RgbLcdSysItemDto> Live => _live;

	public LcdSensors? LastSensors => _sensors;

	public string? Family => _family;

	public RgbLcdBridge? Bridge => _o.Bridge;

	private bool DisplaySuspended => _o.Bridge?.PowerSuspended ?? false;

	public RgbLcdSysFeeder(Options o)
	{
		_o = o;
	}

	public void Start()
	{
		Shared = this;
		_timer = new Timer(delegate(object? _)
		{
			_ = TickAsync();
		}, null, 1000, _o.PeriodMs);
	}

	public void Poke()
	{
		_ = TickAsync();
	}

	public void Silence()
	{
		Interlocked.Increment(ref _generation);
		_lc3Engaged = false;
		_lc3StopId = 0;
		_active = false;
	}

	private void Learn(NetworkHelperClient.RgbLcdReply r)
	{
		string text = r.Lcd?.Family;
		if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()) ? true : false))
		{
			_family = r.Lcd.Family;
		}
		else if (r.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oR())
		{
			_family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb();
		}
		else if (r.Error == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oq())
		{
			_family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA();
		}
		string text2 = r.Lcd?.Kind;
		if (text2 != null)
		{
			_dcKind = text2;
		}
	}

	internal static string DcMode(RgbLcdSysSettings cfg, string? kind, long nowMs)
	{
		DeepCoolKind deepCoolKind = ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExB()) ? DeepCoolKind.Ag : ((kind == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exb()) ? DeepCoolKind.Ls : DeepCoolKind.Ak));
		DeepCoolKind j = deepCoolKind;
		List<string> list = (from m in cfg.Items.Take(cfg.Count).Select(delegate(string i)
			{
				if (i == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.St())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML();
				}
				if (i == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXh())
				{
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml();
				}
				return (!(i == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EXj())) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM();
			})
			where m.Length > 0 && DeepCoolProtocol.ModeSupported(j, m)
			select m).Distinct().ToList();
		if (list.Count != 0)
		{
			return list[(int)(Math.Max(0L, nowMs) / 5000 % list.Count)];
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML();
	}

	private static int Round(float? v, int max)
	{
		if (v.HasValue)
		{
			float valueOrDefault = v.GetValueOrDefault();
			if (!float.IsNaN(valueOrDefault))
			{
				return (int)Math.Clamp(MathF.Round(valueOrDefault), 0f, max);
			}
		}
		return 0;
	}

	private async Task DeepCoolAsync(RgbLcdSysSettings cfg, LcdSensors s, bool allowed)
	{
		if (DisplaySuspended)
		{
			Silence();
			return;
		}
		if (!cfg.On || !allowed)
		{
			if (_active)
			{
				_active = false;
				await _o.Send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()
				}).ConfigureAwait(continueOnCapturedContext: false);
				if (!allowed)
				{
					LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRL());
				}
			}
			return;
		}
		if (!_fast)
		{
			_fast = true;
			_timer?.Change(1000, 1000);
		}
		Func<RgbLcdRequestDto, Task<NetworkHelperClient.RgbLcdReply>> send = _o.Send;
		RgbLcdRequestDto rgbLcdRequestDto = new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ()
		};
		RgbLcdDcDto rgbLcdDcDto = new RgbLcdDcDto
		{
			Mode = DcMode(cfg, _dcKind, _o.Now())
		};
		float? cpuTemp = s.CpuTemp;
		float temp;
		if (cpuTemp.HasValue)
		{
			float valueOrDefault = cpuTemp.GetValueOrDefault();
			if (!float.IsNaN(valueOrDefault))
			{
				temp = valueOrDefault;
				goto IL_01a1;
			}
		}
		temp = 0f;
		goto IL_01a1;
		IL_01a1:
		rgbLcdDcDto.Temp = temp;
		rgbLcdDcDto.Usage = Round(s.CpuLoad, 100);
		rgbLcdDcDto.Power = Round(s.CpuPowerW, 5000);
		rgbLcdDcDto.Freq = Round(s.CpuClockMhz, 20000);
		rgbLcdRequestDto.Dc = rgbLcdDcDto;
		NetworkHelperClient.RgbLcdReply r = await send(rgbLcdRequestDto).ConfigureAwait(continueOnCapturedContext: false);
		Learn(r);
		Settle(r);
	}

	private async Task Lc3Async(RgbLcdSysSettings cfg, bool allowed)
	{
		if (DisplaySuspended)
		{
			Silence();
			return;
		}
		if ((!cfg.On || !allowed) && !_lc3Engaged)
		{
			_active = false;
			_err = null;
			return;
		}
		bool flag = _o.Bridge?.View().Send != null;
		if (!flag)
		{
			flag = !(await RgbLcdBridge.StageLock.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false));
		}
		if (flag)
		{
			return;
		}
		long generation = Volatile.Read(ref _generation);
		try
		{
			if (Volatile.Read(ref _disposed) != 0)
			{
				return;
			}
			NetworkHelperClient.RgbLcdReply rgbLcdReply = await _o.Send(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
			}).ConfigureAwait(continueOnCapturedContext: false);
			Learn(rgbLcdReply);
			if (generation != Volatile.Read(ref _generation) || Volatile.Read(ref _disposed) != 0 || DisplaySuspended)
			{
				return;
			}
			if (!rgbLcdReply.Reached || !rgbLcdReply.Ok)
			{
				_active = false;
				_err = (rgbLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()));
				return;
			}
			if (rgbLcdReply.Lcd?.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm())
			{
				_lc3Engaged = (_active = false);
				return;
			}
			RgbLcdDto lcd = rgbLcdReply.Lcd;
			if (_lc3StopId != 0 && (!Lc3StopSettled(lcd) || _lc3Engaged))
			{
				return;
			}
			_active = _lc3Engaged && lcd.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			if (lcd.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				_err = null;
			}
			else
			{
				string sys = lcd.Sys;
				if (sys != null && sys != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY())
				{
					_err = sys;
				}
			}
			if (lcd.Staged > 0)
			{
				return;
			}
			RgbLcdJobDto job = lcd.Job;
			if ((job != null && job.Running) || lcd.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY())
			{
				return;
			}
			if (lcd.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				_active = false;
				_err = ((lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX() : (lcd.Why ?? lcd.State));
				return;
			}
			if (!_lc3Engaged && lcd.Sys == null)
			{
				_err = null;
			}
			RgbLcdSysSettings rgbLcdSysSettings = RgbLcdSysCatalog.CleanLc3(_o.Settings().Rgb?.LcdSys);
			if (DisplaySuspended)
			{
				Silence();
				return;
			}
			if (!rgbLcdSysSettings.On || !_o.Allowed())
			{
				_active = false;
				if (_lc3Engaged)
				{
					NetworkHelperClient.RgbLcdReply reply = await _o.Send(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
					}).ConfigureAwait(continueOnCapturedContext: false);
					if (generation == Volatile.Read(ref _generation))
					{
						Lc3AcceptStop(reply);
					}
				}
				return;
			}
			List<RgbLcdSysItemDto> items = (_live = RgbLcdSysCatalog.BuildLc3(rgbLcdSysSettings, _sensors));
			NetworkHelperClient.RgbLcdReply rgbLcdReply2 = await _o.Send(new RgbLcdRequestDto
			{
				Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
				Value = 0,
				Items = items,
				Seq = ((!_active) ? 1 : 0)
			}).ConfigureAwait(continueOnCapturedContext: false);
			Learn(rgbLcdReply2);
			if (generation != Volatile.Read(ref _generation))
			{
				return;
			}
			if (rgbLcdReply2.Reached && rgbLcdReply2.Ok)
			{
				if (rgbLcdReply2.Lcd?.Family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm())
				{
					_active = false;
					_err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX();
					return;
				}
				_lc3Engaged = true;
			}
			if (rgbLcdReply2.Lcd?.Sys != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY())
			{
				Settle(rgbLcdReply2);
			}
		}
		finally
		{
			RgbLcdBridge.StageLock.Release();
		}
	}

	private void Lc3AcceptStop(NetworkHelperClient.RgbLcdReply reply)
	{
		_active = false;
		if (reply.Reached && reply.Ok)
		{
			RgbLcdJobDto rgbLcdJobDto = reply.Lcd?.Job;
			if (rgbLcdJobDto != null && rgbLcdJobDto.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL())
			{
				_lc3StopId = rgbLcdJobDto.Id;
				Lc3StopSettled(reply.Lcd);
				return;
			}
		}
		_err = (reply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (reply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()));
	}

	private bool Lc3StopSettled(RgbLcdDto dto)
	{
		RgbLcdJobDto job = dto.Job;
		if (job == null || !(job.Act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) || job.Id != _lc3StopId)
		{
			RgbLcdJobDto job2 = dto.Job;
			if ((job2 != null && job2.Running) || dto.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY())
			{
				return false;
			}
			_lc3StopId = 0;
			_active = false;
			string text = dto.Job?.Act;
			if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk() || ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()) ? true : false))
			{
				_lc3Engaged = false;
			}
			return true;
		}
		if (job.Running)
		{
			return false;
		}
		_lc3StopId = 0;
		_active = false;
		if (job.Ok)
		{
			_lc3Engaged = false;
			_err = null;
		}
		else
		{
			_err = job.Err ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO();
		}
		return true;
	}

	internal async Task TickAsync()
	{
		if (Volatile.Read(ref _disposed) != 0 || Interlocked.Exchange(ref _ticking, 1) == 1)
		{
			return;
		}
		try
		{
			RgbLcdSysSettings raw = _o.Settings().Rgb?.LcdSys;
			RgbLcdSysSettings cfg2 = RgbLcdSysCatalog.Clean(raw);
			if (cfg2.On)
			{
				_o.Bridge?.CancelStartupRestore();
			}
			RgbLcdBridge bridge = _o.Bridge;
			if (bridge != null)
			{
				await bridge.KeepHydroShift2Async(_o.Allowed()).ConfigureAwait(continueOnCapturedContext: false);
				await bridge.KeepPowerAsync(_o.Now()).ConfigureAwait(continueOnCapturedContext: false);
				if (bridge.PowerSuspended)
				{
					Silence();
					_err = null;
					return;
				}
				await bridge.KeepSavedAsync(_o.Now(), delegate
				{
					if (!bridge.PowerSuspended && _o.Allowed())
					{
						RgbSettings rgb = _o.Settings().Rgb;
						if (rgb == null)
						{
							return true;
						}
						RgbLcdSysSettings? lcdSys = rgb.LcdSys;
						if (lcdSys == null)
						{
							return true;
						}
						return !lcdSys.On;
					}
					return false;
				}).ConfigureAwait(continueOnCapturedContext: false);
			}
			LcdSensors sensors = (_sensors = _o.Sensors());
			bool allowed = _o.Allowed();
			string text = _o.Bridge?.Family;
			if ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.op() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() || text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE()) ? true : false)
			{
				_family = _o.Bridge.Family;
			}
			if (_family == null && cfg2.On && allowed)
			{
				NetworkHelperClient.RgbLcdReply rgbLcdReply = await _o.Send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
				}).ConfigureAwait(continueOnCapturedContext: false);
				Learn(rgbLcdReply);
				if (_family == null)
				{
					_active = false;
					_err = (rgbLcdReply.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (rgbLcdReply.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX()));
				}
			}
			if (_family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
			{
				_active = false;
				_err = (cfg2.On ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mP() : null);
				return;
			}
			if (_family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm())
			{
				cfg2 = RgbLcdSysCatalog.CleanLc3(raw);
				_live = RgbLcdSysCatalog.BuildLc3(cfg2, sensors);
				await Lc3Async(cfg2, allowed).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
			List<RgbLcdSysItemDto> items = (_live = RgbLcdSysCatalog.Build(cfg2, sensors));
			if (DisplaySuspended)
			{
				Silence();
			}
			else
			{
				if (_family == null && cfg2.On && allowed)
				{
					return;
				}
				if (_family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA())
				{
					await DeepCoolAsync(cfg2, sensors, allowed).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				if (!cfg2.On)
				{
					if (_active)
					{
						_active = false;
						if (_family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
						{
							await EndLianLi(allowed).ConfigureAwait(continueOnCapturedContext: false);
						}
					}
					await KeepAsync(allowed).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				if (!allowed)
				{
					if (_active)
					{
						_active = false;
						if (_family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
						{
							await EndLianLi(allowed: false).ConfigureAwait(continueOnCapturedContext: false);
						}
						else
						{
							await _o.Send(new RgbLcdRequestDto
							{
								Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
							}).ConfigureAwait(continueOnCapturedContext: false);
						}
						LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRn());
					}
					await KeepAsync(allowed: false).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				NetworkHelperClient.RgbLcdReply r;
				if (_family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
				{
					if (DisplaySuspended)
					{
						Silence();
						return;
					}
					r = await _o.Send(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mo(),
						Value = cfg2.Theme,
						Items = items,
						Seq = ((!_active) ? 1 : 0)
					}).ConfigureAwait(continueOnCapturedContext: false);
					Learn(r);
					if (_family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA())
					{
						await DeepCoolAsync(cfg2, sensors, allowed).ConfigureAwait(continueOnCapturedContext: false);
						return;
					}
					if (_family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb())
					{
						Settle(r);
						return;
					}
				}
				if (DisplaySuspended)
				{
					Silence();
					return;
				}
				r = await _o.Send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
					Data = LcdFrameRenderer.Render(RgbLcdSysCatalog.BuildShown(cfg2, sensors), cfg2.Theme)
				}).ConfigureAwait(continueOnCapturedContext: false);
				Learn(r);
				Settle(r);
				_stopped = false;
				if (r.Reached && r.Ok)
				{
					await BrightAsync(r).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
		}
		catch (Exception ex)
		{
			_err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO();
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRO() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		finally
		{
			Volatile.Write(ref _ticking, 0);
		}
	}

	private void Settle(NetworkHelperClient.RgbLcdReply r)
	{
		if (DisplaySuspended)
		{
			Silence();
			return;
		}
		string err;
		RgbLcdDto lcd2;
		bool flag;
		if (r.Reached && r.Ok)
		{
			if (r.Lcd?.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm())
			{
				RgbLcdDto lcd = r.Lcd;
				_active = lcd != null && lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() && lcd.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
				if (_active)
				{
					_err = null;
					return;
				}
				string sys = r.Lcd.Sys;
				if (sys != null && sys != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY())
				{
					_err = sys;
				}
				else if (r.Lcd.State != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
				{
					_err = ((r.Lcd.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX() : (r.Lcd.Why ?? r.Lcd.State));
				}
				return;
			}
			_active = true;
			string text = r.Lcd?.Sys;
			if (text != null && text != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT())
			{
				err = text;
				goto IL_01e2;
			}
			lcd2 = r.Lcd;
			if (lcd2 != null)
			{
				string family = lcd2.Family;
				if ((family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() || family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA() || family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm()) && !(lcd2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT()))
				{
					flag = true;
					goto IL_01ec;
				}
			}
			flag = false;
			goto IL_01ec;
		}
		if (r.Error != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mi())
		{
			_err = (r.OldHelper ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ExC() : (r.Error ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DMC()));
			_active = false;
		}
		return;
		IL_01ec:
		err = ((!flag) ? null : ((lcd2.State == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX() : (lcd2.Why ?? lcd2.State)));
		goto IL_01e2;
		IL_01e2:
		_err = err;
	}

	private async Task EndLianLi(bool allowed)
	{
		if (DisplaySuspended)
		{
			Silence();
			return;
		}
		if (allowed)
		{
			(string, byte[])? tuple = _o.Store?.ReadContent();
			if (tuple.HasValue)
			{
				(string, byte[]) valueOrDefault = tuple.GetValueOrDefault();
				await RestoreAsync(valueOrDefault).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
		}
		await _o.Send(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.oC(),
			Data = LcdFrameRenderer.Blank(),
			Seq = 1
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task KeepAsync(bool allowed)
	{
		if (DisplaySuspended)
		{
			return;
		}
		LcdStreamStore store = _o.Store;
		LcdStreamStore.Meta meta = store?.ReadMeta();
		if (store == null || meta == null || !meta.Has || (_family != null && _family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb()))
		{
			return;
		}
		long now = _o.Now();
		long? keptAt = _keptAt;
		if (keptAt.HasValue)
		{
			long valueOrDefault = keptAt.GetValueOrDefault();
			if (now - valueOrDefault < _o.KeepEveryMs)
			{
				return;
			}
		}
		_keptAt = now;
		NetworkHelperClient.RgbLcdReply rgbLcdReply = await _o.Send(new RgbLcdRequestDto
		{
			Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
		}).ConfigureAwait(continueOnCapturedContext: false);
		Learn(rgbLcdReply);
		if (DisplaySuspended)
		{
			Silence();
			return;
		}
		RgbLcdDto lcd = rgbLcdReply.Lcd;
		if (lcd == null || !(lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb()))
		{
			return;
		}
		if (!allowed)
		{
			if (lcd.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mp() && !_stopped)
			{
				_stopped = true;
				await _o.Send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq()
				}).ConfigureAwait(continueOnCapturedContext: false);
				LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRl());
			}
			return;
		}
		_stopped = false;
		bool flag = lcd.Content == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw();
		if (flag)
		{
			string state = lcd.State;
			flag = ((state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT() || state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) ? true : false);
		}
		if (flag)
		{
			keptAt = _restoredAt;
			if (keptAt.HasValue)
			{
				long valueOrDefault2 = keptAt.GetValueOrDefault();
				if (now - valueOrDefault2 < 60000)
				{
					goto IL_038f;
				}
			}
			(string, byte[])? tuple = store.ReadContent();
			if (tuple.HasValue)
			{
				(string, byte[]) valueOrDefault3 = tuple.GetValueOrDefault();
				_restoredAt = now;
				await RestoreAsync(valueOrDefault3).ConfigureAwait(continueOnCapturedContext: false);
				return;
			}
		}
		goto IL_038f;
		IL_038f:
		await BrightAsync(rgbLcdReply).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task RestoreAsync((string Type, byte[] Data) c)
	{
		if (!DisplaySuspended)
		{
			NetworkHelperClient.RgbLcdReply rgbLcdReply = await RgbLcdBridge.PushAsync(_o.Send, c.Type, c.Data, () => !DisplaySuspended).ConfigureAwait(continueOnCapturedContext: false);
			LogService.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRM() + c.Type + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + c.Data.Length / 1024 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRm() + (((object)rgbLcdReply != null && rgbLcdReply.Reached && rgbLcdReply.Ok) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GRN()));
			if ((object)rgbLcdReply != null && rgbLcdReply.Reached && rgbLcdReply.Ok)
			{
				await BrightAsync(rgbLcdReply).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	private async Task BrightAsync(NetworkHelperClient.RgbLcdReply r)
	{
		if (DisplaySuspended)
		{
			return;
		}
		RgbLcdDto lcd = r.Lcd;
		if (lcd != null && lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Lb() && lcd.Backlight == -1)
		{
			LcdStreamStore.Meta meta = _o.Store?.ReadMeta();
			if (meta != null && meta.Bright >= 0)
			{
				await _o.Send(new RgbLcdRequestDto
				{
					Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kg(),
					Value = meta.Bright
				}).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public async Task StopAsync()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 0)
		{
			return;
		}
		_timer?.Dispose();
		RgbLcdBridge bridge = _o.Bridge;
		if (bridge != null && bridge.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mE())
		{
			await bridge.StopHydroShift2OnExitAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			if (_family != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm() || DisplaySuspended)
			{
				return;
			}
			long generation = Volatile.Read(ref _generation);
			int i = 0;
			while (Volatile.Read(ref _ticking) != 0 && i < 4)
			{
				await Task.Delay(50).ConfigureAwait(continueOnCapturedContext: false);
				i++;
			}
			bool flag = Volatile.Read(ref _ticking) != 0 || !_lc3Engaged || _o.Bridge?.View().Send != null;
			if (!flag)
			{
				flag = !(await RgbLcdBridge.StageLock.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false));
			}
			if (flag)
			{
				return;
			}
			try
			{
				i = 0;
				while (i < 6 && generation == Volatile.Read(ref _generation) && _lc3Engaged)
				{
					NetworkHelperClient.RgbLcdReply rgbLcdReply = await _o.Send(new RgbLcdRequestDto
					{
						Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
					}).ConfigureAwait(continueOnCapturedContext: false);
					if (generation != Volatile.Read(ref _generation) || !rgbLcdReply.Reached || !rgbLcdReply.Ok)
					{
						break;
					}
					RgbLcdDto lcd = rgbLcdReply.Lcd;
					if (lcd == null || !(lcd.Family == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nm()) || (_lc3StopId != 0 && Lc3StopSettled(lcd) && !_lc3Engaged))
					{
						break;
					}
					RgbLcdJobDto job = lcd.Job;
					if (job != null && job.Running)
					{
						string act = job.Act;
						if (act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mO() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NK() || act == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Nk())
						{
							flag = true;
							goto IL_03da;
						}
					}
					flag = false;
					goto IL_03da;
					IL_03da:
					if (flag)
					{
						break;
					}
					if (!(lcd.Sys == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nY()))
					{
						job = lcd.Job;
						if (job == null || !job.Running)
						{
							NetworkHelperClient.RgbLcdReply reply = await _o.Send(new RgbLcdRequestDto
							{
								Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NL()
							}).ConfigureAwait(continueOnCapturedContext: false);
							if (generation != Volatile.Read(ref _generation))
							{
								break;
							}
							Lc3AcceptStop(reply);
							int stopPoll = 0;
							while (_lc3StopId != 0 && stopPoll < 3)
							{
								await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
								if (generation != Volatile.Read(ref _generation) || !_lc3Engaged)
								{
									break;
								}
								NetworkHelperClient.RgbLcdReply rgbLcdReply2 = await _o.Send(new RgbLcdRequestDto
								{
									Act = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()
								}).ConfigureAwait(continueOnCapturedContext: false);
								if (generation != Volatile.Read(ref _generation))
								{
									break;
								}
								if (rgbLcdReply2.Reached && rgbLcdReply2.Ok)
								{
									RgbLcdDto lcd2 = rgbLcdReply2.Lcd;
									if (lcd2 != null)
									{
										Lc3StopSettled(lcd2);
									}
								}
								stopPoll++;
							}
							break;
						}
					}
					if (i == 5)
					{
						break;
					}
					await Task.Delay(100).ConfigureAwait(continueOnCapturedContext: false);
					i++;
				}
			}
			finally
			{
				RgbLcdBridge.StageLock.Release();
			}
		}
	}

	public void Dispose()
	{
		try
		{
			StopAsync().Wait(TimeSpan.FromMilliseconds(1200.0));
		}
		catch (Exception ex)
		{
			LogService.Warn(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Exc() + ex.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
		if (Shared == this)
		{
			Shared = null;
		}
	}
}
