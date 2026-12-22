using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class ZotacGpuDevice : IRgbDevice
{
	private readonly GpuI2cTarget _target;

	private readonly RgbDriverContext _ctx;

	private readonly ZotacGpuWritePolicy _policy;

	private readonly ZotacGpuFacts _f;

	private readonly int _spacingMs;

	private readonly RgbZone[] _zones = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)
	};

	private bool _valid;

	private ZotacLook _shadow;

	private bool _enabled;

	private long _lastWriteMs = long.MinValue;

	private bool _closed;

	public string Id => _target.DeviceId;

	public RgbFamily Family => RgbFamily.ZotacGpu;

	public RgbBusKind Bus => RgbBusKind.NvI2c;

	public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.LC();

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _target;

	public string FieldLine { get; }

	internal bool ShadowValid => _valid;

	internal ZotacLook Shadow => _shadow;

	internal ZotacGpuDevice(GpuI2cTarget target, GpuAllowRow row, ZotacGpuFacts f, RgbDriverContext ctx)
	{
		_target = target;
		_ctx = ctx;
		_f = f;
		_policy = new ZotacGpuWritePolicy(f.Variant);
		_spacingMs = ((f.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()) ? 200 : ((f.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee()) ? 3 : 20));
		_target.MinSpacingMs = _spacingMs;
		ZotacLook? seed = f.Seed;
		if (seed.HasValue)
		{
			ZotacLook valueOrDefault = seed.GetValueOrDefault();
			_shadow = valueOrDefault;
			_valid = true;
		}
		Name = ((row.Name.Length > 0) ? row.Name : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxS());
		Caps = f.Caps;
		string[] array = new string[13]
		{
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxs(),
			f.Variant,
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(),
			row.Quad.ToString(),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET(),
			ZotacGpuFamily.Via(f.Bus),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXB(),
			row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()),
			_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxT(),
			f.Zones.ToString(),
			f.External ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			(f.Version.Length > 0) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxU() + f.Version) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(),
			null
		};
		seed = f.Seed;
		string text;
		if (seed.HasValue)
		{
			ZotacLook valueOrDefault2 = seed.GetValueOrDefault();
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxu() + valueOrDefault2.Mode + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + valueOrDefault2.Colour.ToHex() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxV() + valueOrDefault2.Bright;
		}
		else
		{
			text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		}
		array[12] = text;
		FieldLine = string.Concat(array);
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
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxv() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxs() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXY());
		}
		else if (!_valid || !(look == _shadow))
		{
			string variant = _f.Variant;
			List<GpuOp> list = ((variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()) ? new List<GpuOp> { ZotacGpuSeq.Set4A(look) } : ((!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE())) ? ((!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb())) ? ZotacGpuSeq.R50Set(_f.Zones, look) : ZotacGpuSeq.V2Set(ZotacGpuSeq.V2SyncZone(_f.Zones, _f.External), look)) : ZotacGpuSeq.TuringSet(look, !_enabled)));
			List<GpuOp> ops = list;
			if (Send(ops))
			{
				_shadow = look;
				_valid = true;
				_enabled = true;
			}
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		_valid = false;
		_enabled = false;
	}

	public void Close()
	{
		_closed = true;
		_valid = false;
	}

	private byte ModeOf(HwMode m)
	{
		string variant = _f.Variant;
		if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()))
		{
			if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() || variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF())
			{
				switch (m)
				{
				case HwMode.Breath:
					return 1;
				case HwMode.Cycle:
				case HwMode.Rainbow:
					return 2;
				default:
					return 0;
				}
			}
			switch (m)
			{
			case HwMode.Breath:
				return 2;
			case HwMode.Cycle:
			case HwMode.Rainbow:
				return 3;
			default:
				return 1;
			}
		}
		switch (m)
		{
		case HwMode.Breath:
			return 3;
		case HwMode.Cycle:
		case HwMode.Rainbow:
			return 4;
		default:
			return 0;
		}
	}

	private ZotacLook Static(Rgb8 c)
	{
		byte mode = ModeOf(HwMode.Static);
		string variant = _f.Variant;
		bool flag = ((variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE() || variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()) ? true : false);
		return new ZotacLook(mode, c, (byte)((!flag) ? 100u : 0u), 0);
	}

	private bool TryLook(RgbOutput o, out ZotacLook look)
	{
		look = default(ZotacLook);
		switch (o.Kind)
		{
		case RgbOutputKind.Off:
			look = Off();
			return true;
		case RgbOutputKind.Frame:
			if (o.Frame.Length < 1)
			{
				return false;
			}
			look = Static(o.Frame[0]);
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

	private ZotacLook Off()
	{
		return new ZotacLook(ModeOf(HwMode.Static), Rgb8.Black, 0, 0);
	}

	private ZotacLook FromIntent(RgbHwIntent h)
	{
		byte b = (byte)Math.Clamp(h.Bright, 0, 100);
		if (h.Mode == HwMode.Off || b == 0)
		{
			return Off();
		}
		if (h.Mode == HwMode.Static)
		{
			return Static(h.Color.ScalePct(b));
		}
		byte speed = ((_f.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()) ? ZotacGpuSeq.TuringSpeed(h.Speed) : ((byte)Math.Clamp(h.Speed, 0, 100)));
		if (_f.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF())
		{
			return new ZotacLook(ModeOf(h.Mode), (h.Mode == HwMode.Breath) ? h.Color.ScalePct(b) : Rgb8.Black, 0, (byte)((Math.Clamp(h.Speed, 0, 100) * 254 + 50) / 100));
		}
		if (_f.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE())
		{
			return new ZotacLook(ModeOf(h.Mode), (h.Mode == HwMode.Breath) ? h.Color.ScalePct(b) : Rgb8.Black, 0, speed);
		}
		return new ZotacLook(ModeOf(h.Mode), (h.Mode == HwMode.Breath) ? h.Color : Rgb8.Black, b, speed);
	}

	private bool Send(List<GpuOp> ops)
	{
		_valid = false;
		Span<byte> readInto = stackalloc byte[32];
		for (int i = 0; i < ops.Count; i++)
		{
			GpuOp op = ops[i];
			if (!_policy.Allows(in op))
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxW() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxs() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXZ() + op.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXz());
				return false;
			}
			if (op.IsWrite)
			{
				long nowMs = _ctx.Clock.NowMs;
				if (_lastWriteMs != long.MinValue && nowMs - _lastWriteMs < _spacingMs)
				{
					_ctx.Clock.Sleep((int)(_lastWriteMs + _spacingMs - nowMs));
				}
			}
			TxResult txResult = (op.IsWrite ? _target.Execute(in op) : _target.Execute(in op, readInto));
			if (txResult != 0)
			{
				if (txResult != TxResult.BusError && (uint)(txResult - 9) > 1u && (uint)(txResult - 12) > 1u)
				{
					RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxw() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxs() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxa() + op.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EV() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxB());
				}
				return false;
			}
			if (op.IsWrite)
			{
				_lastWriteMs = _ctx.Clock.NowMs;
			}
		}
		return true;
	}
}
