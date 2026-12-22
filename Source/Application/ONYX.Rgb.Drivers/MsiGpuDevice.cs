using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class MsiGpuDevice : IRgbDevice
{
	internal const int V1SpacingMs = 5;

	internal const int V1FrameSlotMs = 250;

	internal const int V2FrameSlotMs = 500;

	private readonly GpuI2cTarget _target;

	private readonly RgbDriverContext _ctx;

	private readonly MsiGpuWritePolicy _policy;

	private readonly bool _v2;

	private readonly bool _v1StartFlag;

	private readonly int _spacingMs;

	private readonly int _slotMs;

	private readonly RgbZone[] _zones = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)
	};

	private bool _valid;

	private MsiLook _shadow;

	private long _lastWriteMs = long.MinValue;

	private long _frameStartMs = long.MinValue;

	private bool _closed;

	public string Id => _target.DeviceId;

	public RgbFamily Family => RgbFamily.MsiGpu;

	public RgbBusKind Bus { get; }

	public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.La();

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _target;

	public string FieldLine { get; }

	internal bool V2 => _v2;

	internal bool ShadowValid => _valid;

	internal MsiGpuDevice(GpuI2cTarget target, GpuAllowRow row, MsiGpuFacts f, RgbDriverContext ctx)
	{
		_target = target;
		_ctx = ctx;
		_v2 = f.V2;
		_v1StartFlag = f.V1StartFlag;
		_policy = new MsiGpuWritePolicy(_v2, _v1StartFlag);
		_spacingMs = (_v2 ? 20 : 5);
		_slotMs = (_v2 ? 500 : 250);
		_target.MinSpacingMs = _spacingMs;
		Name = ((row.Name.Length > 0) ? row.Name : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXV());
		Caps = f.Caps;
		Bus = ((f.Bus.Type == GpuBusType.Amd) ? RgbBusKind.AdlI2c : RgbBusKind.NvI2c);
		FieldLine = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRj() + (_v2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + MsiGpuFamily.Via(f.Bus) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXv() + (_v2 ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXw() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXW() + f.Reg22.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()))) + ((!_v2 && !_v1StartFlag) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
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
		if (!TryLook(output, out var look))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXx() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRj() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXY());
		}
		else
		{
			if (_valid && look == _shadow)
			{
				return;
			}
			List<GpuOp> ops;
			if (!_valid)
			{
				ops = Full(look);
			}
			else
			{
				flag = !_v2 && look.Mode == _shadow.Mode && look.Bright == _shadow.Bright && look.Speed == _shadow.Speed;
				if (flag)
				{
					byte mode = look.Mode;
					flag = ((mode == 4 || mode == 19) ? true : false);
				}
				ops = ((!flag) ? ((!_v2 || look.Mode != 19 || _shadow.Mode != 19 || look.Bright != _shadow.Bright) ? Full(look) : MsiGpuSeq.V2Light(look.Colour)) : MsiGpuSeq.V1ColourFrame(look.Colour, _v1StartFlag));
			}
			if (Send(ops))
			{
				_shadow = look;
				_valid = true;
			}
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		_valid = false;
	}

	public void Close()
	{
		_closed = true;
		_valid = false;
	}

	private List<GpuOp> Full(MsiLook look)
	{
		if (!_v2)
		{
			return MsiGpuSeq.V1Set(look.Mode, look.Bright / 20, look.Speed, look.Colour, _v1StartFlag);
		}
		return look.Mode switch
		{
			1 => MsiGpuSeq.V2Set(1, 0, 0, null, null), 
			19 => MsiGpuSeq.V2Set(19, look.Bright / 20, 0, null, look.Colour), 
			4 => MsiGpuSeq.V2Set(4, look.Bright / 20, look.Speed, null, null, look.Colour, look.Colour), 
			8 => MsiGpuSeq.V2Set(8, look.Bright / 20, look.Speed, 0, null), 
			_ => MsiGpuSeq.V2Set(7, look.Bright / 20, look.Speed, 0, null), 
		};
	}

	private bool TryLook(RgbOutput o, out MsiLook look)
	{
		look = default(MsiLook);
		switch (o.Kind)
		{
		case RgbOutputKind.Off:
			look = MsiLook.Off;
			return true;
		case RgbOutputKind.Frame:
			if (o.Frame.Length < 1)
			{
				return false;
			}
			look = new MsiLook(19, o.Frame[0], 100, 0);
			return true;
		case RgbOutputKind.Hw:
			if (o.Hw.Length < 1)
			{
				return false;
			}
			look = FromIntent(o.Hw[0]);
			return true;
		default:
			return false;
		}
	}

	private MsiLook FromIntent(RgbHwIntent h)
	{
		switch (h.Mode)
		{
		case HwMode.Off:
			return MsiLook.Off;
		case HwMode.Static:
			return new MsiLook(19, h.Color.ScalePct(h.Bright), 100, 0);
		default:
		{
			int num = MsiGpuSeq.Level(h.Bright, _v2);
			if (_v2 && num == 0)
			{
				return MsiLook.Off;
			}
			byte speed = MsiGpuSeq.SpeedByte(h.Speed);
			return h.Mode switch
			{
				HwMode.Breath => new MsiLook(4, h.Color, (byte)(num * 20), speed), 
				HwMode.Rainbow => new MsiLook(8, Rgb8.Black, (byte)(num * 20), speed), 
				_ => new MsiLook(7, Rgb8.Black, (byte)(num * 20), speed), 
			};
		}
		}
	}

	private bool Send(List<GpuOp> ops)
	{
		if (ops.Count == 0)
		{
			return true;
		}
		_valid = false;
		for (int i = 0; i < ops.Count; i++)
		{
			GpuOp op = ops[i];
			if (!_policy.Allows(in op))
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXy() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRj() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXZ() + op.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXz());
				return false;
			}
			long nowMs = _ctx.Clock.NowMs;
			if (i == 0 && _frameStartMs != long.MinValue && nowMs - _frameStartMs < _slotMs)
			{
				_ctx.Clock.Sleep((int)(_frameStartMs + _slotMs - nowMs));
				nowMs = _ctx.Clock.NowMs;
			}
			if (_lastWriteMs != long.MinValue && nowMs - _lastWriteMs < _spacingMs)
			{
				_ctx.Clock.Sleep((int)(_lastWriteMs + _spacingMs - nowMs));
			}
			if (i == 0)
			{
				_frameStartMs = _ctx.Clock.NowMs;
			}
			TxResult txResult = _target.Execute(in op);
			if (txResult != 0)
			{
				if (txResult != TxResult.BusError && (uint)(txResult - 9) > 1u && (uint)(txResult - 12) > 1u)
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxA() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRj() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxa() + op.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxB());
				}
				return false;
			}
			_lastWriteMs = _ctx.Clock.NowMs;
		}
		return true;
	}
}
