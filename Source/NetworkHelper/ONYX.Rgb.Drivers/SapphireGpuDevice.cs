using System;
using System.Collections.Generic;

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

	private string _controlSource = "native";

	private string _controlIntent = "native";

	private long _externalWrittenAt = long.MinValue;

	public string Id => _target.DeviceId;

	public RgbFamily Family => RgbFamily.SapphireGpu;

	public RgbBusKind Bus => RgbBusKind.AdlI2c;

	public string Brand => "sapphire";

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
				return (uint)_ext == ((_controlSource == "external") ? 1u : 0u);
			}
			return false;
		}
	}

	public bool ExternalRefreshDue
	{
		get
		{
			if (_controlSource == "external")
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
		Name = ((row.Name.Length > 0) ? row.Name : "Sapphire GPU");
		SapphireV3Snapshot snapshot = f.Snapshot;
		FieldLine = "sapphire-gpu v3 " + row.Quad.ToString() + " " + SapphireGpuFamily.Via(f.Bus) + " addr 0x28 regs 0F=" + snapshot.External.ToString("X2") + " 10=" + snapshot.Mode.ToString("X2") + " 11=" + snapshot.Speed11.ToString("X2") + " 13=" + snapshot.Speed13.ToString("X2") + " 15=" + snapshot.Speed15.ToString("X2") + " 16=" + snapshot.Speed16.ToString("X2") + " 1A=" + snapshot.R.ToString("X2") + " 1B=" + snapshot.G.ToString("X2") + " 1C=" + snapshot.B.ToString("X2");
	}

	public string ResolveControlSource(string intent)
	{
		return intent switch
		{
			"native" => "native", 
			"external" => "external", 
			"preserve" => (Snapshot.External == 1) ? "external" : "native", 
			_ => throw new ArgumentException("Unknown Sapphire control source", "intent"), 
		};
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
		RgbLog.Info("sapphire-gpu source device=" + Id + " requested=" + intent + " resolved=" + text + " detected_external=" + Snapshot.External.ToString("X2") + " reason=" + ((intent == "preserve") ? "preserve_detected_source" : "explicit_setting") + " readback=not_sampled");
		return flag;
	}

	public void Apply(RgbOutput output)
	{
		bool flag = _closed || output == null;
		if (!flag)
		{
			DeviceHealthState health = _target.Health;
			bool flag2 = (uint)(health - 3) <= 2u;
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		byte mode;
		byte speed;
		Rgb8 colour;
		if (_controlSource == "external")
		{
			if (ExternalRefreshDue)
			{
				SendExternal();
			}
		}
		else if (!TryFrame(output, out mode, out speed, out colour))
		{
			RgbLog.Once("sapphire-gpu:bad-output:" + Id, "sapphire-gpu " + Id + ": output without a colour ignored");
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
			RgbLog.Info("sapphire-gpu transition device=" + Id + " source=" + _controlSource + " detected_external=" + Snapshot.External.ToString("X2") + " intended_external=" + ((_controlSource == "external") ? "01" : "00") + " intended_mode=" + (intendedMode?.ToString("X2") ?? "unchanged") + " attempts=" + _transitionAttempts + " completed=" + _transitionCompleted + " last_sequence=" + (_valid ? "transport_accepted" : "incomplete") + " last_reg=" + _lastWriteReg.ToString("X2") + " last_result=" + (_lastWriteResult?.ToString() ?? "exception") + " elapsed_ms=" + Math.Max(0L, nowMs - started) + " health=" + _target.Health.ToString() + " reinits=" + _reinitCount + " last_reinit=" + (_lastReinit?.ToString() ?? "none") + " intent=" + _controlIntent + " readback=not_sampled");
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
			RgbLog.Once("sapphire-gpu:policy:" + Id, "sapphire-gpu " + Id + ": own write-set refused reg 0x" + reg.ToString("X2") + "=" + v.ToString("X2"));
			return false;
		}
		_lastWriteResult = null;
		TxResult txResult = _target.Execute(GpuOp.WriteByteData(reg, v));
		_lastWriteResult = txResult;
		if (txResult != TxResult.Ok)
		{
			_valid = false;
			if ((txResult != TxResult.BusError && (uint)(txResult - 9) > 1u && (uint)(txResult - 12) > 1u) || 1 == 0)
			{
				RgbLog.Once("sapphire-gpu:refused:" + Id, "sapphire-gpu " + Id + ": port refused reg 0x" + reg.ToString("X2") + " (" + txResult.ToString() + ")");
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
