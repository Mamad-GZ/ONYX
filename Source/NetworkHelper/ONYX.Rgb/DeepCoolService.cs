using System;
using System.IO;

namespace ONYX.Rgb;

public sealed class DeepCoolService
{
	public const int ReopenMs = 3000;

	public const int ForeignEveryMs = 10000;

	public const int InfoEveryMs = 5000;

	private readonly Func<DeepCoolOpen> _open;

	private readonly Func<long> _now;

	private readonly Action<Action> _run;

	private readonly Func<bool> _foreignCheck;

	private readonly object _gate = new object();

	private IDeepCoolLink? _link;

	private DeepCoolModel? _model;

	private bool _se;

	private bool _inited;

	private bool _busy;

	private bool _foreign;

	private string _state = "unknown";

	private string? _why;

	private string? _sys;

	private long? _nextOpenAt;

	private long? _foreignAt;

	private long? _infoAt;

	public DeepCoolService(Func<DeepCoolOpen> open, Func<long> nowMs, Action<Action> run, Func<bool>? foreign = null)
	{
		_open = open;
		_now = nowMs;
		_run = run;
		_foreignCheck = foreign ?? ((Func<bool>)(() => false));
	}

	public bool Handle(RgbLcdRequestDto? req, out RgbLcdDto dto, out string? err)
	{
		err = null;
		lock (_gate)
		{
			long num = _now();
			switch (req?.Act)
			{
			case "info":
			{
				if (_busy || _link != null)
				{
					break;
				}
				long? infoAt = _infoAt;
				if (infoAt.HasValue)
				{
					long valueOrDefault = infoAt.GetValueOrDefault();
					if (num - valueOrDefault < 5000)
					{
						break;
					}
				}
				_infoAt = num;
				Start(() =>
				{
					Ensure(_now());
				});
				break;
			}
			case "dc":
			{
				RgbLcdDcDto dc = req.Dc;
				bool flag = dc == null;
				if (!flag)
				{
					bool flag2;
					switch (dc.Mode)
					{
					case "temp":
					case "usage":
					case "power":
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					flag = !flag2;
				}
				bool flag3 = flag;
				if (!flag3)
				{
					int usage = dc.Usage;
					bool flag2 = ((usage < 0 || usage > 100) ? true : false);
					flag3 = flag2;
				}
				bool flag4 = flag3;
				if (!flag4)
				{
					int usage = dc.Power;
					bool flag2 = ((usage < 0 || usage > 5000) ? true : false);
					flag4 = flag2;
				}
				bool flag5 = flag4;
				if (!flag5)
				{
					int usage = dc.Freq;
					bool flag2 = ((usage < 0 || usage > 20000) ? true : false);
					flag5 = flag2;
				}
				bool flag6 = flag5 || float.IsNaN(dc.Temp);
				if (!flag6)
				{
					float temp = dc.Temp;
					bool flag2 = ((temp < -50f || temp > 250f) ? true : false);
					flag6 = flag2;
				}
				if (flag6)
				{
					err = "bad_value";
				}
				else if (!_busy)
				{
					DeepCoolReading reading = new DeepCoolReading(dc.Temp, dc.Usage, dc.Power, dc.Freq, dc.Mode);
					Start(() =>
					{
						WriteStatus(reading);
					});
				}
				break;
			}
			case "stop":
				if (!_busy)
				{
					Start(Stop);
				}
				break;
			default:
				err = "bad_request";
				break;
			}
			dto = Snapshot();
			return err == null;
		}
	}

	private void Start(Action work)
	{
		_busy = true;
		_run(() =>
		{
			try
			{
				work();
			}
			catch (InvalidOperationException ex)
			{
				RgbLog.Once("deepcool:guard", "deepcool " + ex.Message);
				Close("guard");
			}
			catch (Exception ex2)
			{
				RgbLog.Once("deepcool:job:" + ex2.GetType().Name, "deepcool job threw " + ex2.GetType().Name + ": " + ex2.Message);
				Close("internal");
			}
			finally
			{
				lock (_gate)
				{
					_busy = false;
				}
			}
		});
	}

	private bool Ensure(long now)
	{
		long? foreignAt = _foreignAt;
		if (foreignAt.HasValue)
		{
			long valueOrDefault = foreignAt.GetValueOrDefault();
			if (now - valueOrDefault < 10000)
			{
				goto IL_0066;
			}
		}
		_foreignAt = now;
		bool foreign = _foreignCheck();
		lock (_gate)
		{
			_foreign = foreign;
		}
		goto IL_0066;
		IL_0066:
		if (_link != null)
		{
			return true;
		}
		foreignAt = _nextOpenAt;
		if (foreignAt.HasValue)
		{
			long valueOrDefault2 = foreignAt.GetValueOrDefault();
			if (now < valueOrDefault2)
			{
				return false;
			}
		}
		DeepCoolOpen deepCoolOpen = _open();
		if (deepCoolOpen.Link == null || (object)deepCoolOpen.Model == null)
		{
			_nextOpenAt = now + 3000;
			lock (_gate)
			{
				_state = deepCoolOpen.State;
				_why = (string.IsNullOrEmpty(deepCoolOpen.Why) ? null : deepCoolOpen.Why);
				_model = deepCoolOpen.Model;
			}
			RgbLog.Once("deepcool:unavailable:" + deepCoolOpen.State + ":" + deepCoolOpen.Why, "deepcool open unavailable model=" + (deepCoolOpen.Model?.Name ?? "unknown") + " state=" + deepCoolOpen.State + " reason=" + deepCoolOpen.Why);
			return false;
		}
		_link = deepCoolOpen.Link;
		_inited = false;
		lock (_gate)
		{
			_model = deepCoolOpen.Model;
			_se = deepCoolOpen.Se;
			_state = "ok";
			_why = null;
		}
		RgbLog.Once("deepcool:open:" + deepCoolOpen.Model.Pid.ToString("x4"), "deepcool " + deepCoolOpen.Model.Name + " (" + deepCoolOpen.Model.Kind.ToString() + (deepCoolOpen.Se ? ", SE" : "") + ") opened");
		return true;
	}

	private void Send(byte[] r)
	{
		if (!DeepCoolProtocol.Allowed(_model.Kind, _se, r))
		{
			throw new InvalidOperationException("guard: refused " + BitConverter.ToString(r, 0, 12));
		}
		if (!_link.Write(r))
		{
			throw new IOException("write");
		}
	}

	private void WriteStatus(DeepCoolReading reading)
	{
		if (!Ensure(_now()))
		{
			lock (_gate)
			{
				_sys = ((_state == "none") ? "no_device" : (_why ?? _state));
				return;
			}
		}
		try
		{
			if (!_inited)
			{
				foreach (byte[] item in DeepCoolProtocol.Init(_model.Kind, _se))
				{
					Send(item);
				}
				_inited = true;
			}
			string mode = (DeepCoolProtocol.ModeSupported(_model.Kind, reading.Mode) ? reading.Mode : "temp");
			Send(DeepCoolProtocol.Status(_model.Kind, _se, reading with
			{
				Mode = mode
			}));
			lock (_gate)
			{
				_sys = "ok";
			}
		}
		catch (IOException)
		{
			Close("write");
		}
	}

	private void Stop()
	{
		if (_link != null)
		{
			DeepCoolModel model = _model;
			if ((object)model != null)
			{
				byte[] array = DeepCoolProtocol.Idle(model.Kind, _se);
				if (array != null)
				{
					try
					{
						Send(array);
					}
					catch (IOException)
					{
					}
				}
			}
		}
		Close(null);
		lock (_gate)
		{
			_sys = null;
		}
	}

	private void Close(string? why)
	{
		try
		{
			_link?.Dispose();
		}
		catch (Exception ex)
		{
			RgbLog.Once("deepcool:close", "deepcool close threw " + ex.GetType().Name);
		}
		_link = null;
		_inited = false;
		if (why != null)
		{
			_nextOpenAt = _now() + 3000;
			lock (_gate)
			{
				_state = "error";
				_why = why;
				_sys = why;
			}
			RgbLog.Once("deepcool:drop:" + why, "deepcool link dropped (" + why + ")");
		}
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdDto rgbLcdDto = new RgbLcdDto
		{
			Family = "deepcool",
			State = _state,
			Why = _why,
			Model = _model?.Name,
			Kind = _model?.Kind.ToString().ToLowerInvariant()
		};
		DeepCoolModel model = _model;
		rgbLcdDto.SysMax = (((object)model != null && model.SingleValue) ? 2 : 0);
		rgbLcdDto.Sys = _sys;
		rgbLcdDto.Foreign = _foreign;
		return rgbLcdDto;
	}
}
