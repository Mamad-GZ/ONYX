using System;
using System.IO;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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

	private string _state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP();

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
			string text = req?.Act;
			if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mp()))
			{
				if (!(text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MQ()))
				{
					if (text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mq())
					{
						if (!_busy)
						{
							Start(Stop);
						}
					}
					else
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mr();
					}
				}
				else
				{
					RgbLcdDcDto dc = req.Dc;
					bool flag = dc == null;
					if (!flag)
					{
						string mode = dc.Mode;
						flag = (!(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML()) && !(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ml()) && !(mode == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MM())) || 1 == 0;
					}
					bool flag2 = flag;
					if (!flag2)
					{
						int usage = dc.Usage;
						flag2 = ((usage < 0 || usage > 100) ? true : false);
					}
					bool flag3 = flag2;
					if (!flag3)
					{
						int power = dc.Power;
						flag3 = ((power < 0 || power > 5000) ? true : false);
					}
					bool flag4 = flag3;
					if (!flag4)
					{
						int freq = dc.Freq;
						flag4 = ((freq < 0 || freq > 20000) ? true : false);
					}
					bool flag5 = flag4 || float.IsNaN(dc.Temp);
					if (!flag5)
					{
						float temp = dc.Temp;
						flag5 = ((temp < -50f || temp > 250f) ? true : false);
					}
					if (flag5)
					{
						err = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MR();
					}
					else if (!_busy)
					{
						DeepCoolReading reading = new DeepCoolReading(dc.Temp, dc.Usage, dc.Power, dc.Freq, dc.Mode);
						Start(delegate
						{
							WriteStatus(reading);
						});
					}
				}
			}
			else if (!_busy && _link == null)
			{
				long? infoAt = _infoAt;
				if (infoAt.HasValue)
				{
					long valueOrDefault = infoAt.GetValueOrDefault();
					if (num - valueOrDefault < 5000)
					{
						goto IL_023c;
					}
				}
				_infoAt = num;
				Start(delegate
				{
					Ensure(_now());
				});
			}
			goto IL_023c;
			IL_023c:
			dto = Snapshot();
			return err == null;
		}
	}

	private void Start(Action work)
	{
		_busy = true;
		_run(delegate
		{
			try
			{
				work();
			}
			catch (InvalidOperationException ex)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etv(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mu() + ex.Message);
				Close(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ol());
			}
			catch (Exception ex2)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etW() + ex2.GetType().Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.etw() + ex2.GetType().Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cz() + ex2.Message);
				Close(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.NO());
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
				goto IL_0064;
			}
		}
		_foreignAt = now;
		bool foreign = _foreignCheck();
		lock (_gate)
		{
			_foreign = foreign;
		}
		goto IL_0064;
		IL_0064:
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MS() + deepCoolOpen.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + deepCoolOpen.Why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ms() + (deepCoolOpen.Model?.Name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CP()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.JF() + deepCoolOpen.State + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + deepCoolOpen.Why);
			return false;
		}
		_link = deepCoolOpen.Link;
		_inited = false;
		lock (_gate)
		{
			_model = deepCoolOpen.Model;
			_se = deepCoolOpen.Se;
			_state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			_why = null;
		}
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mt() + deepCoolOpen.Model.Pid.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MU()), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mu() + deepCoolOpen.Model.Name + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + deepCoolOpen.Model.Kind.ToString() + (deepCoolOpen.Se ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MV() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mv());
		return true;
	}

	private void Send(byte[] r)
	{
		if (!DeepCoolProtocol.Allowed(_model.Kind, _se, r))
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MW() + BitConverter.ToString(r, 0, 12));
		}
		if (!_link.Write(r))
		{
			throw new IOException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
		}
	}

	private void WriteStatus(DeepCoolReading reading)
	{
		if (!Ensure(_now()))
		{
			lock (_gate)
			{
				_sys = ((_state == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MX() : (_why ?? _state));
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
			string mode = (DeepCoolProtocol.ModeSupported(_model.Kind, reading.Mode) ? reading.Mode : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ML());
			Send(DeepCoolProtocol.Status(_model.Kind, _se, reading with
			{
				Mode = mode
			}));
			lock (_gate)
			{
				_sys = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MT();
			}
		}
		catch (IOException)
		{
			Close(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mw());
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mx(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MY() + ex.GetType().Name);
		}
		_link = null;
		_inited = false;
		if (why != null)
		{
			_nextOpenAt = _now() + 3000;
			lock (_gate)
			{
				_state = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.My();
				_why = why;
				_sys = why;
			}
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.MZ() + why, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Mz() + why + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
		}
	}

	private RgbLcdDto Snapshot()
	{
		RgbLcdDto obj = new RgbLcdDto
		{
			Family = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.mA(),
			State = _state,
			Why = _why,
			Model = _model?.Name,
			Kind = _model?.Kind.ToString().ToLowerInvariant()
		};
		DeepCoolModel model = _model;
		obj.SysMax = (((object)model != null && model.SingleValue) ? 2 : 0);
		obj.Sys = _sys;
		obj.Foreign = _foreign;
		return obj;
	}
}
