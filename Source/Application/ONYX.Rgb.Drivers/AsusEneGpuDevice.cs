using System;
using System.Collections.Generic;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class AsusEneGpuDevice : IRgbDevice
{
	private static readonly string[] GpuVersions = new string[7]
	{
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewa(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXm(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXN(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXn(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXF(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXO(),
		_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXo()
	};

	private readonly GpuI2cTarget _t;

	private readonly GpuAllowRow _row;

	private readonly AsusEneGpuPolicy _policy;

	private readonly RgbDriverContext _ctx;

	private readonly AsusGpuPacer _pacer;

	private readonly byte[] _one = new byte[1];

	private RgbZone[] _zones = Array.Empty<RgbZone>();

	private int _n;

	private bool _ready;

	private bool _closed;

	private int _shMode = -1;

	private int _shSpeed = -1;

	private int _shDir = -1;

	private int _shDirectSel = -1;

	private int[] _shEffect = Array.Empty<int>();

	private int[] _shDirect = Array.Empty<int>();

	private bool _applyPending;

	public string Id => _t.DeviceId;

	public RgbFamily Family => RgbFamily.AsusEneGpu;

	public RgbBusKind Bus => AsusGpu.BusOf(_row);

	public string Brand => RgbWireNames.BrandOf(RgbFamily.AsusEneGpu);

	public string Name { get; }

	public RgbDeviceCaps Caps { get; private set; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _t;

	public string FieldLine { get; private set; }

	internal int LedCount => _n;

	internal string Version { get; private set; } = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();


	internal AsusEneGpuDevice(GpuI2cTarget target, GpuAllowRow row, AsusEneGpuPolicy policy, RgbDriverContext ctx)
	{
		_t = target;
		_row = row;
		_policy = policy;
		_ctx = ctx;
		_pacer = new AsusGpuPacer(ctx.Clock);
		Name = AsusGpu.SafeName(row.Name, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FwZ());
		Caps = CapsFor(row, 0)with
		{
			ReadOnly = true
		};
		FieldLine = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXC() + ((row.Bus == GpuBusType.Amd) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXA()) + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXc();
	}

	internal static RgbDeviceCaps CapsFor(GpuAllowRow row, int leds)
	{
		int streamMaxFps = ((row.Bus == GpuBusType.Nv && leds > 0 && 2 * leds * 2 <= 80) ? 2 : 0);
		return new RgbDeviceCaps(AsusGpu.ClassOf(row), RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, streamMaxFps, HwSpeed: true, HwBrightness: false, PreferHwForFree: true);
	}

	internal void RunStageB()
	{
		bool flag = _t.BeginBurst(long.MinValue);
		try
		{
			if (!flag)
			{
				AsusGpu.FailClosed(_t, TxResult.Held, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXD());
				return;
			}
			byte[] array = new byte[16];
			if (!ReadRange(4144, array))
			{
				return;
			}
			if (IsMicron(array))
			{
				AsusGpu.FailClosed(_t, TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXd());
				return;
			}
			byte[] array2 = new byte[16];
			if (!ReadRange(4096, array2))
			{
				return;
			}
			string text = VersionString(array2);
			if (Array.IndexOf(GpuVersions, text) < 0)
			{
				AsusGpu.FailClosed(_t, TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXE() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.vz() + _row.Quad);
				return;
			}
			byte[] array3 = new byte[64];
			if (!ReadRange(7168, array3))
			{
				return;
			}
			byte b = array3[3];
			if (b < 1 || b > 30)
			{
				AsusGpu.FailClosed(_t, TxResult.NotPermitted, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXe() + b);
				return;
			}
			Version = text;
			_n = b;
			_policy.LedCount = b;
			_zones = new RgbZone[b];
			for (int i = 0; i < b; i++)
			{
				_zones[i] = new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, i, 1);
			}
			_shEffect = NewShadow(b);
			_shDirect = NewShadow(b);
			Caps = CapsFor(_row, b);
			int num = ((text == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXF()) ? 19 : 27);
			FieldLine = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXC() + ((_row.Bus == GpuBusType.Amd) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXa() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXA()) + _row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXf() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXG() + b + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXg() + num.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXH() + Hex(array3);
			_ready = true;
		}
		finally
		{
			if (flag)
			{
				_t.EndBurst();
			}
		}
	}

	private bool ReadRange(int start, byte[] into)
	{
		for (int i = 0; i < into.Length; i++)
		{
			if (!_ctx.Hold.DetectionAllowed)
			{
				AsusGpu.FailClosed(_t, TxResult.Held, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXh());
				return false;
			}
			Func<bool> gpuDeferred = _ctx.GpuDeferred;
			if (gpuDeferred != null && gpuDeferred())
			{
				AsusGpu.FailClosed(_t, TxResult.Held, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXI());
				return false;
			}
			_pacer.Before(2);
			GpuI2cTarget t = _t;
			GpuOp first = Pointer(start + i);
			GpuOp second = GpuOp.ReadByteData(129);
			TxResult txResult = t.ExecutePair(in first, in second, _one);
			if (txResult != 0)
			{
				AsusGpu.FailClosed(_t, txResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXi() + (start + i).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EH()));
				return false;
			}
			into[i] = _one[0];
		}
		return true;
	}

	private static bool IsMicron(byte[] b)
	{
		if (b[0] == 77 && b[1] == 105 && b[2] == 99 && b[3] == 114 && b[4] == 111 && b[5] == 110)
		{
			return b[6] == 0;
		}
		return false;
	}

	private static string VersionString(byte[] b)
	{
		StringBuilder stringBuilder = new StringBuilder(15);
		for (int i = 0; i < 15 && b[i] != 0; i++)
		{
			stringBuilder.Append((char)((b[i] >= 32 && b[i] <= 126) ? b[i] : 63));
		}
		return stringBuilder.ToString();
	}

	private static string Hex(byte[] b)
	{
		StringBuilder stringBuilder = new StringBuilder(b.Length * 2);
		foreach (byte b2 in b)
		{
			stringBuilder.Append(b2.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		}
		return stringBuilder.ToString();
	}

	private static int[] NewShadow(int n)
	{
		int[] array = new int[n];
		Array.Fill(array, -1);
		return array;
	}

	internal static GpuOp Pointer(int reg)
	{
		return GpuOp.WriteWordData(0, (ushort)((uint)((reg & 0xFF) << 8) | ((uint)(reg >> 8) & 0xFFu)));
	}

	public void Apply(RgbOutput output)
	{
		if (_closed || !_ready || output == null || !AsusGpu.Usable(_t))
		{
			return;
		}
		switch (output.Kind)
		{
		case RgbOutputKind.Off:
			WriteModeIfChanged(0, 0, 0);
			break;
		case RgbOutputKind.Frame:
			if (output.Frame.Length != _n)
			{
				RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXJ() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXj() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXK() + output.Frame.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXk() + _n);
			}
			else if (output.Streaming)
			{
				DirectFrame(output.Frame);
			}
			else if (WriteModeIfChanged(1, 0, 0))
			{
				WriteEffectColours(output.Frame);
			}
			break;
		case RgbOutputKind.Hw:
			ApplyHw(output.Hw);
			break;
		}
	}

	private void ApplyHw(RgbHwIntent[] hw)
	{
		if (hw.Length != _n && hw.Length != 1)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXL() + Id, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXj() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXl() + hw.Length + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXM() + _n);
			return;
		}
		if (!AsusGpu.TryLeading(hw, out var lead))
		{
			WriteModeIfChanged(0, 0, 0);
			return;
		}
		int num = lead.Mode switch
		{
			HwMode.Static => 1, 
			HwMode.Breath => 2, 
			HwMode.Cycle => 4, 
			_ => 5, 
		};
		int speed = ((num != 1) ? SpeedByte(lead.Speed) : 0);
		if (WriteModeIfChanged(num, speed, 0) && (uint)(num - 1) <= 1u)
		{
			Rgb8[] array = new Rgb8[_n];
			for (int i = 0; i < _n; i++)
			{
				RgbHwIntent rgbHwIntent = ((hw.Length == 1) ? hw[0] : hw[i]);
				array[i] = ((rgbHwIntent.Mode == HwMode.Off) ? Rgb8.Black : AsusGpu.Scale(rgbHwIntent.Color, rgbHwIntent.Bright));
			}
			WriteEffectColours(array);
		}
	}

	internal static int SpeedByte(int s)
	{
		return 4 - RgbMath.RoundHalfUp((double)(Math.Clamp(s, 0, 100) * 4) / 100.0);
	}

	private bool WriteModeIfChanged(int mode, int speed, int dir)
	{
		if (_shMode == mode && _shSpeed == speed && _shDir == dir && _shDirectSel == 0)
		{
			return true;
		}
		_shMode = (_shSpeed = (_shDir = (_shDirectSel = -1)));
		if (!WriteModeRegisters(mode, speed, dir) || !ClearDirect())
		{
			return false;
		}
		_shMode = mode;
		_shSpeed = speed;
		_shDir = dir;
		_shDirectSel = 0;
		return true;
	}

	internal bool WriteModeRegisters(int mode, int speed, int dir)
	{
		if (WriteByte(32801, mode) && WriteByte(32802, speed) && WriteByte(32803, dir))
		{
			return WriteByte(32928, 1);
		}
		return false;
	}

	private bool ClearDirect()
	{
		if (WriteByte(32800, 0))
		{
			return WriteByte(32928, 1);
		}
		return false;
	}

	internal bool WriteModeSequence(int mode, int speed, int dir)
	{
		_shMode = (_shSpeed = (_shDir = (_shDirectSel = -1)));
		if (WriteModeRegisters(mode, speed, dir))
		{
			return ClearDirect();
		}
		return false;
	}

	private bool WriteEffectColours(Rgb8[] colours)
	{
		for (int i = 0; i < _n; i++)
		{
			int num = Pack(colours[i]);
			if (_shEffect[i] != num)
			{
				_applyPending = true;
				if (!WriteLed(33120, i, colours[i]))
				{
					return false;
				}
				_shEffect[i] = num;
			}
		}
		if (!_applyPending)
		{
			return true;
		}
		if (!WriteByte(32928, 1))
		{
			return false;
		}
		_applyPending = false;
		return true;
	}

	private void DirectFrame(Rgb8[] frame)
	{
		if (_shDirectSel != 1)
		{
			_shDirectSel = -1;
			if (!WriteByte(32800, 1) || !WriteByte(32928, 1))
			{
				return;
			}
			_shDirectSel = 1;
		}
		for (int i = 0; i < _n; i++)
		{
			int num = Pack(frame[i]);
			if (_shDirect[i] != num)
			{
				if (!WriteLed(33024, i, frame[i]))
				{
					break;
				}
				_shDirect[i] = num;
			}
		}
	}

	private bool WriteByte(int reg, int value)
	{
		_pacer.Before(2);
		GpuI2cTarget t = _t;
		GpuOp first = Pointer(reg);
		GpuOp second = GpuOp.WriteByteData(1, (byte)value);
		return t.ExecutePair(in first, in second) == TxResult.Ok;
	}

	private bool WriteLed(int area, int index, Rgb8 c)
	{
		_pacer.Before(2);
		GpuI2cTarget t = _t;
		GpuOp first = Pointer(area + 3 * index);
		GpuOp second = GpuOp.WriteSmbusBlock(3, new byte[3] { c.R, c.B, c.G });
		return t.ExecutePair(in first, in second) == TxResult.Ok;
	}

	private static int Pack(Rgb8 c)
	{
		return (c.R << 16) | (c.G << 8) | c.B;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_shMode = (_shSpeed = (_shDir = (_shDirectSel = -1)));
		Array.Fill(_shEffect, -1);
		Array.Fill(_shDirect, -1);
		_applyPending = false;
	}

	public void Close()
	{
		_closed = true;
	}
}
