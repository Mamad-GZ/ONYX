using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class SapphireGpuDevice : IRgbDevice
{
	public const string NativeSource = "native";

	public const string ExternalSource = "external";

	public const string PreserveSource = "preserve";

	public const int ExternalReassertMs = 60000;

	private readonly GpuI2cTarget _target;

	private readonly IRgbClock _clock;

	private readonly RgbZone[] _zones = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)
	};

	private bool _valid;

	private byte _ext;

	private byte _mode;

	private byte _speed;

	private byte _r;

	private byte _g;

	private byte _b;

	private bool _closed;

	private long _transitionLogAt = long.MinValue;

	private long _transitionAttempts;

	private long _transitionCompleted;

	private long _reinitCount;

	private bool _transitionFailureLogged;

	private RgbReinitReason? _lastReinit;

	private TxResult? _lastWriteResult;

	private byte _lastWriteReg;

	private string _controlSource = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();

	private string _controlIntent = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();

	private long _externalWrittenAt = long.MinValue;

	public string Id => _target.DeviceId;

	public RgbFamily Family => RgbFamily.SapphireGpu;

	public RgbBusKind Bus => RgbBusKind.AdlI2c;

	public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LD();

	public string Name { get; }

	public RgbDeviceCaps Caps => SapphireGpuFamily.Caps;

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _target;

	public string FieldLine { get; }

	public SapphireV3Snapshot Snapshot { get; }

	public string ControlSource => _controlSource;

	public string ControlIntent => _controlIntent;

	public bool SourceApplied
	{
		get
		{
			if (_valid)
			{
				return (uint)_ext == ((_controlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()) ? 1u : 0u);
			}
			return false;
		}
	}

	public bool ExternalRefreshDue
	{
		get
		{
			if (_controlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN())
			{
				if (_valid && _ext == 1 && _externalWrittenAt != long.MinValue)
				{
					return _clock.NowMs - _externalWrittenAt >= 60000;
				}
				return true;
			}
			return false;
		}
	}

	internal bool ShadowValid => _valid;

	internal (byte Ext, byte Mode, byte Speed, Rgb8 Colour) ShadowForTest => (Ext: _ext, Mode: _mode, Speed: _speed, Colour: new Rgb8(_r, _g, _b));

	internal SapphireGpuDevice(GpuI2cTarget target, GpuAllowRow row, SapphireGpuFacts f, IRgbClock clock)
	{
		_target = target;
		_clock = clock;
		Snapshot = f.Snapshot;
		Name = ((row.Name.Length > 0) ? row.Name : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxb());
		SapphireV3Snapshot snapshot = f.Snapshot;
		FieldLine = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxC() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + SapphireGpuFamily.Via(f.Bus) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxc() + snapshot.External.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxD() + snapshot.Mode.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxd() + snapshot.Speed11.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxE() + snapshot.Speed13.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxe() + snapshot.Speed15.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxF() + snapshot.Speed16.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxf() + snapshot.R.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxG() + snapshot.G.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxg() + snapshot.B.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
	}

	public string ResolveControlSource(string intent)
	{
		if (!(intent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg()))
		{
			if (!(intent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()))
			{
				if (intent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl())
				{
					if (Snapshot.External != 1)
					{
						return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();
					}
					return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN();
				}
				throw new ArgumentException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxH(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cfc());
			}
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dfg();
	}

	public bool SetControlSource(string intent)
	{
		string text = ResolveControlSource(intent);
		bool flag = _controlSource != text;
		bool flag2 = _controlIntent != intent;
		_controlIntent = intent;
		if (!flag && !flag2)
		{
			return false;
		}
		_controlSource = text;
		if (flag)
		{
			_valid = false;
		}
		_transitionLogAt = long.MinValue;
		RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxh() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dpR() + intent + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxI() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxi() + Snapshot.External.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.em() + ((intent == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWl()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxj() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxJ()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwL());
		return flag;
	}

	public void Apply(RgbOutput output)
	{
		bool flag = _closed || output == null;
		if (!flag)
		{
			flag = (uint)(_target.Health - 3) <= 2u;
		}
		if (flag)
		{
			return;
		}
		byte mode;
		byte speed;
		Rgb8 colour;
		if (_controlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN())
		{
			if (ExternalRefreshDue)
			{
				SendExternal();
			}
		}
		else if (!TryFrame(output, out mode, out speed, out colour))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxK() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUl() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXY());
		}
		else if (!_valid || _ext != 0 || mode != _mode || speed != _speed)
		{
			SendFull(mode, speed, colour);
		}
		else if (mode == 6 && (colour.R == _r || Write(26, colour.R)) && (colour.G == _g || Write(27, colour.G)) && colour.B != _b)
		{
			Write(28, colour.B);
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		_valid = false;
		_reinitCount++;
		_lastReinit = reason;
	}

	public void Close()
	{
		_closed = true;
		_valid = false;
	}

	private bool TryFrame(RgbOutput o, out byte mode, out byte speed, out Rgb8 colour)
	{
		mode = 7;
		speed = 0;
		colour = Rgb8.Black;
		switch (o.Kind)
		{
		case RgbOutputKind.Off:
			return true;
		case RgbOutputKind.Frame:
			if (o.Frame.Length < 1)
			{
				return false;
			}
			mode = 6;
			colour = o.Frame[0];
			return true;
		case RgbOutputKind.Hw:
		{
			if (o.Hw.Length < 1)
			{
				return false;
			}
			RgbHwIntent rgbHwIntent = o.Hw[0];
			switch (rgbHwIntent.Mode)
			{
			case HwMode.Off:
				return true;
			case HwMode.Rainbow:
				mode = 0;
				speed = SapphireV3Seq.RainbowSpeed(rgbHwIntent.Speed);
				return true;
			case HwMode.Cycle:
				mode = 2;
				speed = SapphireV3Seq.CycleSpeed(rgbHwIntent.Speed);
				return true;
			default:
				mode = 6;
				colour = rgbHwIntent.Color.ScalePct(rgbHwIntent.Bright);
				return true;
			}
		}
		default:
			return false;
		}
	}

	private void SendFull(byte mode, byte speed, Rgb8 colour)
	{
		_valid = false;
		_transitionAttempts++;
		long nowMs = _clock.NowMs;
		List<GpuOp> list = SapphireV3Seq.Full(mode, speed, colour);
		try
		{
			foreach (GpuOp item in list)
			{
				if (!Write(item.Reg, item.Data.Span[0]))
				{
					return;
				}
			}
			if (mode == 7 || SapphireV3Seq.SpeedRegOf(mode) == 0)
			{
				_speed = 0;
			}
			_valid = true;
			_transitionCompleted++;
		}
		finally
		{
			ReportTransition(mode, nowMs);
		}
	}

	private void SendExternal()
	{
		_valid = false;
		_transitionAttempts++;
		long nowMs = _clock.NowMs;
		try
		{
			if (Write(15, 1))
			{
				_valid = true;
				_externalWrittenAt = _clock.NowMs;
				_transitionCompleted++;
			}
		}
		finally
		{
			ReportTransition(null, nowMs);
		}
	}

	private void ReportTransition(byte? intendedMode, long started)
	{
		long nowMs = _clock.NowMs;
		bool flag = _transitionLogAt == long.MinValue || nowMs - _transitionLogAt >= 60000;
		if (flag || (!_valid && !_transitionFailureLogged))
		{
			if (flag)
			{
				_transitionFailureLogged = false;
			}
			if (!_valid)
			{
				_transitionFailureLogged = true;
			}
			RgbLog.Info(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsG() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kK() + _controlSource + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxi() + Snapshot.External.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxk() + ((_controlSource == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWN()) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRd() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dwG()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxL() + (intendedMode?.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dtk()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.en() + _transitionAttempts + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxl() + _transitionCompleted + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxM() + (_valid ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxm() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Cy()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxN() + _lastWriteReg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxn() + (_lastWriteResult?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.et()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.nf() + Math.Max(0L, nowMs - started) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxO() + _target.Health.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxo() + _reinitCount + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxP() + (_lastReinit?.ToString() ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.kw()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxp() + _controlIntent + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EwL());
			_transitionLogAt = nowMs;
			_transitionAttempts = (_transitionCompleted = (_reinitCount = 0L));
		}
	}

	private bool Write(byte reg, byte v)
	{
		_lastWriteReg = reg;
		_lastWriteResult = TxResult.NotPermitted;
		if (!SapphireV3Seq.WriteAllowed(reg, v))
		{
			_valid = false;
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxQ() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUl() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxq() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + v.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			return false;
		}
		_lastWriteResult = null;
		GpuI2cTarget target = _target;
		GpuOp op = GpuOp.WriteByteData(reg, v);
		TxResult txResult = target.Execute(in op);
		_lastWriteResult = txResult;
		if (txResult != 0)
		{
			_valid = false;
			if (txResult != TxResult.BusError && (uint)(txResult - 9) > 1u && (uint)(txResult - 12) > 1u)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxR() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUl() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxr() + reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh());
			}
			return false;
		}
		switch (reg)
		{
		case 15:
			_ext = v;
			break;
		case 16:
			_mode = v;
			break;
		case 26:
			_r = v;
			break;
		case 27:
			_g = v;
			break;
		case 28:
			_b = v;
			break;
		default:
			_speed = v;
			break;
		}
		return true;
	}
}
