using System;
using System.Collections.Generic;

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

	public string Brand => "zotac";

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
		_spacingMs = ((f.Variant == "4a") ? 200 : ((f.Variant == "rtx50") ? 3 : 20));
		_target.MinSpacingMs = _spacingMs;
		ZotacLook? seed = f.Seed;
		if (seed.HasValue)
		{
			ZotacLook valueOrDefault = seed.GetValueOrDefault();
			_shadow = valueOrDefault;
			_valid = true;
		}
		Name = ((row.Name.Length > 0) ? row.Name : "ZOTAC GPU");
		Caps = f.Caps;
		string[] array = new string[13]
		{
			"zotac-gpu ",
			f.Variant,
			" ",
			row.Quad.ToString(),
			" ",
			ZotacGpuFamily.Via(f.Bus),
			" addr 0x",
			row.Addr7.ToString("X2"),
			" zones ",
			f.Zones.ToString(),
			f.External ? "+ext" : "",
			(f.Version.Length > 0) ? (" ver " + f.Version) : "",
			null
		};
		seed = f.Seed;
		string text;
		if (seed.HasValue)
		{
			ZotacLook valueOrDefault2 = seed.GetValueOrDefault();
			text = " state mode " + valueOrDefault2.Mode + " " + valueOrDefault2.Colour.ToHex() + " b" + valueOrDefault2.Bright;
		}
		else
		{
			text = "";
		}
		array[12] = text;
		FieldLine = string.Concat(array);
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
		if (!flag)
		{
			if (!TryLook(output, out var look))
			{
				RgbLog.Once("zotac-gpu:bad-output:" + Id, "zotac-gpu " + Id + ": output without a colour ignored");
			}
			else if ((!_valid || !(look == _shadow)) && Send(_f.Variant switch
			{
				"4a" => new List<GpuOp> { ZotacGpuSeq.Set4A(look) }, 
				"turing" => ZotacGpuSeq.TuringSet(look, !_enabled), 
				"v2" => ZotacGpuSeq.V2Set(ZotacGpuSeq.V2SyncZone(_f.Zones, _f.External), look), 
				_ => ZotacGpuSeq.R50Set(_f.Zones, look), 
			}))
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
		switch (_f.Variant)
		{
		case "turing":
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
		case "v2":
		case "4a":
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
		default:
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
	}

	private ZotacLook Static(Rgb8 c)
	{
		byte mode = ModeOf(HwMode.Static);
		string variant = _f.Variant;
		bool flag = ((variant == "turing" || variant == "4a") ? true : false);
		return new ZotacLook(mode, c, (byte)((!flag) ? 100u : 0u), 0);
	}

	private bool TryLook(RgbOutput o, out ZotacLook look)
	{
		look = default;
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
		byte speed = ((_f.Variant == "turing") ? ZotacGpuSeq.TuringSpeed(h.Speed) : ((byte)Math.Clamp(h.Speed, 0, 100)));
		if (_f.Variant == "4a")
		{
			return new ZotacLook(ModeOf(h.Mode), (h.Mode == HwMode.Breath) ? h.Color.ScalePct(b) : Rgb8.Black, 0, (byte)((Math.Clamp(h.Speed, 0, 100) * 254 + 50) / 100));
		}
		if (_f.Variant == "turing")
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
				RgbLog.Once("zotac-gpu:policy:" + Id, "zotac-gpu " + Id + ": own write-set refused " + op.ToString() + "; sequence dropped");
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
			if (txResult != TxResult.Ok)
			{
				if ((txResult != TxResult.BusError && (uint)(txResult - 9) > 1u && (uint)(txResult - 12) > 1u) || 1 == 0)
				{
					RgbLog.Once("zotac-gpu:refused:" + Id, "zotac-gpu " + Id + ": port refused " + op.ToString() + " (" + txResult.ToString() + "); sequence dropped");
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
