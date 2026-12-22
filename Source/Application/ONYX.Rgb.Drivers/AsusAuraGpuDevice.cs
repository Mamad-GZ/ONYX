using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class AsusAuraGpuDevice : IRgbDevice
{
	private readonly GpuI2cTarget _t;

	private readonly GpuAllowRow _row;

	private readonly RgbZone[] _zones = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, 0, 1)
	};

	private readonly int[] _shadow = new int[4] { -1, -1, -1, -1 };

	private bool _closed;

	public string Id => _t.DeviceId;

	public RgbFamily Family => RgbFamily.AsusAuraGpu;

	public RgbBusKind Bus => AsusGpu.BusOf(_row);

	public string Brand => RgbWireNames.BrandOf(RgbFamily.AsusAuraGpu);

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _t;

	public string FieldLine { get; }

	internal AsusAuraGpuDevice(GpuI2cTarget target, GpuAllowRow row, string identity)
	{
		_t = target;
		_row = row;
		Caps = CapsFor(row);
		Name = AsusGpu.SafeName(row.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwZ());
		FieldLine = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwz() + ((row.Bus == GpuBusType.Amd) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXA()) + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXB() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXb() + identity;
	}

	internal static RgbDeviceCaps CapsFor(GpuAllowRow row)
	{
		return new RgbDeviceCaps(AsusGpu.ClassOf(row), RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: true);
	}

	public void Apply(RgbOutput output)
	{
		if (_closed || output == null || !AsusGpu.Usable(_t))
		{
			return;
		}
		switch (output.Kind)
		{
		case RgbOutputKind.Off:
			Off();
			break;
		case RgbOutputKind.Frame:
			if (output.Frame.Length != 0 && SetMode(1))
			{
				SetColour(output.Frame[0]);
			}
			break;
		case RgbOutputKind.Hw:
		{
			if (!AsusGpu.TryLeading(output.Hw, out var lead))
			{
				Off();
				break;
			}
			switch (lead.Mode)
			{
			case HwMode.Static:
				if (SetMode(1))
				{
					SetColour(AsusGpu.Scale(lead.Color, lead.Bright));
				}
				break;
			case HwMode.Breath:
				if (SetMode(2))
				{
					SetColour(AsusGpu.Scale(lead.Color, lead.Bright));
				}
				break;
			default:
				SetMode(4);
				break;
			}
			break;
		}
		}
	}

	private void Off()
	{
		if (SetColour(Rgb8.Black))
		{
			SetMode(1);
		}
	}

	private bool SetMode(byte mode)
	{
		return Write(7, mode);
	}

	private bool SetColour(Rgb8 c)
	{
		if (Write(4, c.R) && Write(5, c.G))
		{
			return Write(6, c.B);
		}
		return false;
	}

	private bool Write(byte reg, byte value)
	{
		int num = reg - 4;
		if (_shadow[num] == value)
		{
			return true;
		}
		GpuI2cTarget t = _t;
		GpuOp op = GpuOp.WriteByteData(reg, value);
		if (t.Execute(in op) != 0)
		{
			return false;
		}
		_shadow[num] = value;
		return true;
	}

	public void Reinit(RgbReinitReason reason)
	{
		for (int i = 0; i < _shadow.Length; i++)
		{
			_shadow[i] = -1;
		}
	}

	public void Close()
	{
		_closed = true;
	}
}
