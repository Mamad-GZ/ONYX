using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class GigabyteGpuDevice : IRgbDevice
{
	private enum Op
	{
		Off,
		Static,
		Breath,
		Cycle,
		Rainbow,
		Direct
	}

	private readonly record struct ZoneCmd(Op Op, Rgb8 Colour, int Speed, int Bright, bool MaxBright)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHD());
			stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHd());
			builder.Append(Op.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Rg());
			builder.Append(Colour.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.iC());
			builder.Append(Speed.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ic());
			builder.Append(Bright.ToString());
			builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHE());
			builder.Append(MaxBright.ToString());
			return true;
		}
	}

	private readonly GpuI2cTarget _target;

	private readonly GpuAllowRow _row;

	private readonly GigabyteGpuVariant _v;

	private readonly BlackwellLayout? _layout;

	private readonly RgbDriverContext _ctx;

	private readonly RgbZone[] _zones;

	private readonly bool _sharedDirectColor;

	private readonly byte[]?[] _bwShadow = new byte[8][];

	private byte[]? _f1Mode;

	private byte[]? _f1Colour;

	private List<byte[]>? _f2Shadow;

	private bool _eliteReady;

	private long _lastWriteMs = long.MinValue;

	private volatile bool _closed;

	public string Id => _target.DeviceId;

	public RgbFamily Family => RgbFamily.GigabyteGpu;

	public RgbBusKind Bus
	{
		get
		{
			if (_row.Bus != 0)
			{
				return RgbBusKind.AdlI2c;
			}
			return RgbBusKind.NvI2c;
		}
	}

	public string Brand => _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.jI();

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _target;

	public string FieldLine { get; }

	public GigabyteGpuVariant Variant => _v;

	public BlackwellLayout? Layout => _layout;

	internal GigabyteGpuDevice(GpuI2cTarget target, GpuAllowRow row, GigabyteGpuVariant v, string replyHex, RgbDeviceCaps caps, RgbDriverContext ctx)
	{
		_target = target;
		_row = row;
		_v = v;
		_ctx = ctx;
		Caps = caps;
		_layout = ((v == GigabyteGpuVariant.Blackwell) ? GigabyteGpuFrames.LayoutFor(row.Layout) : null);
		_sharedDirectColor = v == GigabyteGpuVariant.Blackwell && row.Bus == GpuBusType.Nv && row.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.qX() && row.Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.aPx();
		_target.MinSpacingMs = ((v == GigabyteGpuVariant.Blackwell) ? 120 : 0);
		int num;
		if (v != GigabyteGpuVariant.Fusion2Elite)
		{
			BlackwellLayout? layout = _layout;
			num = (((object)layout == null) ? 1 : layout.UiZones.Length);
		}
		else
		{
			num = 4;
		}
		int num2 = num;
		_zones = new RgbZone[num2];
		for (int i = 0; i < num2; i++)
		{
			_zones[i] = new RgbZone(RgbGroup.Gpu, RgbZoneKind.GpuZone, i, 1);
		}
		Name = CleanName(row.Name);
		FieldLine = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXP() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + ((row.Bus == GpuBusType.Nv) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dX() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dx()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ES() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + row.Variant + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + row.Layout + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FOo() + row.WriteLen + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXp() + row.Order + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXQ() + replyHex;
	}

	public void Apply(RgbOutput output)
	{
		if (!_closed && output != null && (uint)(_target.Health - 1) <= 1u && TryCommands(output, out var cmds))
		{
			switch (_v)
			{
			case GigabyteGpuVariant.Blackwell:
				ApplyBlackwell(cmds);
				break;
			case GigabyteGpuVariant.Fusion2:
				ApplyFusion2(cmds[0]);
				break;
			case GigabyteGpuVariant.Fusion2Elite:
				ApplyElite(cmds);
				break;
			default:
				ApplyFusion1(cmds[0]);
				break;
			}
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		Array.Clear(_bwShadow);
		_f1Mode = null;
		_f1Colour = null;
		_f2Shadow = null;
		_eliteReady = false;
	}

	public void Close()
	{
		_closed = true;
	}

	private bool TryCommands(RgbOutput o, out ZoneCmd[] cmds)
	{
		int num = _zones.Length;
		cmds = new ZoneCmd[num];
		switch (o.Kind)
		{
		case RgbOutputKind.Off:
		{
			for (int j = 0; j < num; j++)
			{
				cmds[j] = new ZoneCmd(Op.Off, Rgb8.Black, 0, 0, MaxBright: true);
			}
			return true;
		}
		case RgbOutputKind.Frame:
		{
			if (o.Frame == null || o.Frame.Length != num)
			{
				string key2 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXq() + Id;
				string[] obj2 = new string[6]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXR(),
					Id,
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXr(),
					null,
					null,
					null
				};
				Rgb8[] frame = o.Frame;
				obj2[3] = ((frame != null) ? frame.Length : (-1)).ToString();
				obj2[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXS();
				obj2[5] = num.ToString();
				RgbLog.Once(key2, string.Concat(obj2));
				return false;
			}
			bool flag = o.Streaming && Caps.StreamMaxFps > 0;
			Rgb8 rgb = ((flag && _sharedDirectColor) ? AverageDirectColor(o.Frame) : default(Rgb8));
			for (int k = 0; k < num; k++)
			{
				cmds[k] = new ZoneCmd((!flag) ? Op.Static : Op.Direct, (flag && _sharedDirectColor) ? rgb : o.Frame[k], 0, 100, MaxBright: true);
			}
			return true;
		}
		case RgbOutputKind.Hw:
		{
			if (o.Hw == null || o.Hw.Length != num)
			{
				string key = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXs() + Id;
				string[] obj = new string[6]
				{
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXR(),
					Id,
					_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXT(),
					null,
					null,
					null
				};
				RgbHwIntent[] hw = o.Hw;
				obj[3] = ((hw != null) ? hw.Length : (-1)).ToString();
				obj[4] = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXS();
				obj[5] = num.ToString();
				RgbLog.Once(key, string.Concat(obj));
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				RgbHwIntent rgbHwIntent = o.Hw[i];
				if (_v == GigabyteGpuVariant.Fusion2Elite && rgbHwIntent.Bright > 0 && rgbHwIntent.Mode != HwMode.Static)
				{
					return false;
				}
				Op op = ((rgbHwIntent.Bright > 0) ? (rgbHwIntent.Mode switch
				{
					HwMode.Static => Op.Static, 
					HwMode.Breath => Op.Breath, 
					HwMode.Cycle => Op.Cycle, 
					HwMode.Rainbow => Op.Rainbow, 
					_ => Op.Off, 
				}) : Op.Off);
				Op op2 = op;
				cmds[i] = new ZoneCmd(op2, rgbHwIntent.Color, rgbHwIntent.Speed, rgbHwIntent.Bright, MaxBright: false);
			}
			return true;
		}
		default:
			return false;
		}
	}

	private static Rgb8 AverageDirectColor(ReadOnlySpan<Rgb8> frame)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		ReadOnlySpan<Rgb8> readOnlySpan = frame;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			Rgb8 rgb = readOnlySpan[i];
			num += rgb.R;
			num2 += rgb.G;
			num3 += rgb.B;
		}
		return new Rgb8((byte)((num + frame.Length / 2) / frame.Length), (byte)((num2 + frame.Length / 2) / frame.Length), (byte)((num3 + frame.Length / 2) / frame.Length));
	}

	private void ApplyBlackwell(ZoneCmd[] cmds)
	{
		BlackwellLayout layout = _layout;
		for (int i = 0; i < layout.HwZones.Length; i++)
		{
			int num = layout.HwZones[i];
			byte[] array = BlackwellFrameFor(cmds[layout.HwToUi[i]], num, layout);
			if (cmds[layout.HwToUi[i]].Op == Op.Direct || !Same(_bwShadow[num], array))
			{
				if (Send(array) != 0)
				{
					break;
				}
				_bwShadow[num] = array;
			}
		}
	}

	private static byte[] BlackwellFrameFor(ZoneCmd c, int hw, BlackwellLayout layout)
	{
		return c.Op switch
		{
			Op.Off => GigabyteGpuFrames.BlackwellOff(hw), 
			Op.Direct => GigabyteGpuFrames.BlackwellDirect(c.Colour, hw), 
			Op.Static => GigabyteGpuFrames.BlackwellStatic(c.Colour, (byte)(c.MaxBright ? 10 : GigabyteGpuFrames.BlackwellBright(c.Bright)), hw), 
			Op.Breath => GigabyteGpuFrames.BlackwellFrame(18, 2, GigabyteGpuFrames.BlackwellSpeed(c.Speed), 10, c.Colour, hw), 
			Op.Cycle => GigabyteGpuFrames.BlackwellFrame(18, 5, GigabyteGpuFrames.BlackwellSpeed(c.Speed), GigabyteGpuFrames.BlackwellBright(c.Bright), c.Colour, hw), 
			_ => GigabyteGpuFrames.BlackwellFrame(18, (byte)(layout.HasWave ? 6u : 5u), GigabyteGpuFrames.BlackwellSpeed(c.Speed), GigabyteGpuFrames.BlackwellBright(c.Bright), c.Colour, hw), 
		};
	}

	private void ApplyFusion1(ZoneCmd c)
	{
		int writeLen = _row.WriteLen;
		byte[] array;
		byte[] array2;
		switch (c.Op)
		{
		case Op.Off:
			array = GigabyteGpuFrames.Fusion1Mode(writeLen, 1, 5, 99);
			array2 = GigabyteGpuFrames.Fusion1Colour(writeLen, Rgb8.Black);
			break;
		case Op.Static:
		case Op.Direct:
			array = GigabyteGpuFrames.Fusion1Mode(writeLen, 1, 5, (byte)(c.MaxBright ? 99 : GigabyteGpuFrames.FusionBright(c.Bright)));
			array2 = GigabyteGpuFrames.Fusion1Colour(writeLen, c.Colour);
			break;
		case Op.Breath:
			array = GigabyteGpuFrames.Fusion1Mode(writeLen, 2, GigabyteGpuFrames.Fusion1Speed(c.Speed), GigabyteGpuFrames.FusionBright(c.Bright));
			array2 = GigabyteGpuFrames.Fusion1Colour(writeLen, c.Colour);
			break;
		default:
			array = GigabyteGpuFrames.Fusion1Mode(writeLen, 17, GigabyteGpuFrames.Fusion1Speed(c.Speed), GigabyteGpuFrames.FusionBright(c.Bright));
			array2 = null;
			break;
		}
		if (!Same(_f1Mode, array))
		{
			_f1Mode = null;
			if (Send(array) != 0)
			{
				return;
			}
			_f1Mode = array;
			_f1Colour = null;
		}
		if (array2 == null)
		{
			_f1Colour = null;
		}
		else if (!Same(_f1Colour, array2))
		{
			_f1Colour = null;
			if (Send(array2) == TxResult.Ok)
			{
				_f1Colour = array2;
			}
		}
	}

	private void ApplyFusion2(ZoneCmd c)
	{
		Rgb8[] array = new Rgb8[5];
		List<byte[]> list;
		switch (c.Op)
		{
		case Op.Off:
			Array.Fill(array, Rgb8.Black);
			list = GigabyteGpuFrames.Fusion2Sequence(1, 0, 99, 0, array, withColour: true);
			break;
		case Op.Static:
		case Op.Direct:
			Array.Fill(array, c.Colour);
			list = GigabyteGpuFrames.Fusion2Sequence(1, 0, (byte)(c.MaxBright ? 99 : GigabyteGpuFrames.FusionBright(c.Bright)), 0, array, withColour: true);
			break;
		case Op.Breath:
			Array.Fill(array, c.Colour);
			list = GigabyteGpuFrames.Fusion2Sequence(2, GigabyteGpuFrames.Fusion2Speed(c.Speed), 99, 0, array, withColour: true);
			break;
		default:
			Array.Fill(array, c.Colour);
			list = GigabyteGpuFrames.Fusion2Sequence(3, GigabyteGpuFrames.Fusion2Speed(c.Speed), GigabyteGpuFrames.FusionBright(c.Bright), 0, array, withColour: false);
			break;
		}
		if (SameSequence(_f2Shadow, list))
		{
			return;
		}
		_f2Shadow = null;
		foreach (byte[] item in list)
		{
			if (Send(item) != 0)
			{
				return;
			}
		}
		_f2Shadow = list;
	}

	private void ApplyElite(ZoneCmd[] cmds)
	{
		Rgb8[] array = new Rgb8[4];
		for (int i = 0; i < array.Length; i++)
		{
			ZoneCmd zoneCmd = cmds[i];
			Op op = zoneCmd.Op;
			if ((uint)op > 1u && op != Op.Direct)
			{
				return;
			}
			ref Rgb8 reference = ref array[i];
			Rgb8 rgb = ((zoneCmd.Op == Op.Off) ? Rgb8.Black : (zoneCmd.MaxBright ? zoneCmd.Colour : Scale(zoneCmd.Colour, zoneCmd.Bright)));
			reference = rgb;
		}
		List<byte[]> list = GigabyteGpuFrames.EliteSequence(array);
		if (_eliteReady && SameSequence(_f2Shadow, list))
		{
			return;
		}
		_f2Shadow = null;
		if (!_eliteReady)
		{
			foreach (byte[] item in GigabyteGpuFrames.EliteInit())
			{
				if (Send(item) != 0)
				{
					return;
				}
			}
			_eliteReady = true;
		}
		foreach (byte[] item2 in list)
		{
			if (Send(item2) != 0)
			{
				return;
			}
		}
		_f2Shadow = list;
	}

	private static Rgb8 Scale(Rgb8 c, int bright)
	{
		int num = Math.Clamp(bright, 0, 100);
		return new Rgb8((byte)((c.R * num + 50) / 100), (byte)((c.G * num + 50) / 100), (byte)((c.B * num + 50) / 100));
	}

	private TxResult Send(byte[] frame)
	{
		GpuOp op = GpuOp.RawWrite(frame);
		int num = _target.SpacingFor(in op);
		if (num > 0 && _lastWriteMs != long.MinValue)
		{
			long num2 = num - (_ctx.Clock.NowMs - _lastWriteMs);
			if (num2 > 0)
			{
				_ctx.Clock.Sleep((int)Math.Min(num2, num));
			}
		}
		TxResult txResult = _target.Execute(in op);
		bool flag;
		switch (txResult)
		{
		case TxResult.Ok:
			_lastWriteMs = _ctx.Clock.NowMs;
			return txResult;
		case TxResult.BusError:
		case TxResult.RateLimited:
		case TxResult.Held:
		case TxResult.DeviceDisabled:
		case TxResult.TransportClosed:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag)
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXt() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.CU() + txResult, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXR() + Id + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXU() + txResult);
		}
		return txResult;
	}

	private static bool Same(byte[]? a, byte[] b)
	{
		return a?.AsSpan().SequenceEqual(b) ?? false;
	}

	private static bool SameSequence(List<byte[]>? a, List<byte[]> b)
	{
		if (a == null || a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < b.Count; i++)
		{
			if (!Same(a[i], b[i]))
			{
				return false;
			}
		}
		return true;
	}

	internal static string Hex(ReadOnlySpan<byte> b)
	{
		StringBuilder stringBuilder = new StringBuilder(b.Length * 3);
		for (int i = 0; i < b.Length; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append(b[i].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
		}
		return stringBuilder.ToString();
	}

	private static string CleanName(string? name)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = name ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX();
		foreach (char c in text)
		{
			if (c >= ' ' && c <= '~' && stringBuilder.Length < 64)
			{
				stringBuilder.Append(c);
			}
		}
		string text2 = stringBuilder.ToString().Trim();
		if (text2.Length != 0)
		{
			return text2;
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXu();
	}
}
