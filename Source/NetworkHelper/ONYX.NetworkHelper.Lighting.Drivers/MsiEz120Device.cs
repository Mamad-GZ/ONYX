using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class MsiEz120Device : IRgbDevice, IRgbDeviceExtras
{
	private enum Mode
	{
		Unknown,
		Static,
		Hw
	}

	public const int MinChangeMs = 350;

	public const int StreamMaxFps = 3;

	public const int SequenceGapMs = 46;

	public const int Leds = 24;

	internal static readonly RgbDeviceCaps DeviceCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Cycle | RgbHwModes.Rainbow, 3, HwSpeed: true, HwBrightness: true, PreferHwForFree: true, ReadOnly: false, 350);

	private static readonly RgbZone[] ZoneList = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 1, 24)
	};

	private readonly HidPort _port;

	private readonly RgbDriverContext _ctx;

	private Mode _mode;

	private Rgb8? _shadow;

	private int _mask = 511;

	private (byte Mode, byte Speed, byte Bright) _hw;

	private byte[]? _hwRow;

	private bool _closed;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.MsiEz120;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "msi";

	public string Name => "MSI EZ120";

	public RgbDeviceCaps Caps => DeviceCaps;

	public IReadOnlyList<RgbZone> Zones => ZoneList;

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	public RgbFanInfo? Fans { get; } = new RgbFanInfo("msi", 0, 0);

	public IReadOnlyList<string> NamedZones { get; } = Array.Empty<string>();

	private int Allow => MsiEz120Packets.SegMask(_ctx.OptFor(Id, "seg"));

	internal MsiEz120Device(HidPort port, RgbDriverContext ctx, string id, string fieldLine)
	{
		_port = port;
		_ctx = ctx;
		Id = id;
		FieldLine = fieldLine;
	}

	public void Apply(RgbOutput output)
	{
		bool flag = _closed || output == null;
		if (!flag)
		{
			DeviceHealthState health = _port.Health;
			bool flag2 = (uint)(health - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		switch (output.Kind)
		{
		case RgbOutputKind.Off:
			SetColour(Rgb8.Black, (_mode == Mode.Static) ? _mask : Allow);
			break;
		case RgbOutputKind.Frame:
		{
			if (output.Frame.Length != 24)
			{
				RgbLog.Once("ez120:frame:" + Id, "ez120 frame of " + output.Frame.Length + " leds on " + Id);
				break;
			}
			RgbPremIntent prem = output.Prem;
			if ((object)prem == null || !ApplyPremium(prem))
			{
				var (c, mask) = MsiEz120Packets.Project(output.Frame, Allow);
				SetColour(c, mask);
			}
			break;
		}
		case RgbOutputKind.Hw:
		{
			RgbHwIntent[] hw = output.Hw;
			for (int i = 0; i < hw.Length; i++)
			{
				RgbHwIntent rgbHwIntent = hw[i];
				if (rgbHwIntent.Mode == HwMode.Off)
				{
					continue;
				}
				HwMode mode = rgbHwIntent.Mode;
				if ((uint)(mode - 3) <= 1u)
				{
					if (rgbHwIntent.Bright <= 0)
					{
						SetColour(Rgb8.Black, Allow);
					}
					else
					{
						SetHw((byte)((rgbHwIntent.Mode == HwMode.Rainbow) ? 4 : 3), MsiEz120Packets.SpeedByte(rgbHwIntent.Speed), MsiEz120Packets.BrightByte(rgbHwIntent.Bright), Allow, null);
					}
				}
				else
				{
					SetColour(rgbHwIntent.Color.ScalePct(rgbHwIntent.Bright), Allow);
				}
				return;
			}
			SetColour(Rgb8.Black, Allow);
			break;
		}
		}
	}

	private void SetColour(Rgb8 c, int mask)
	{
		if (_mode == Mode.Static && _mask == mask)
		{
			if (!(_shadow == c))
			{
				if (_port.Send(HidReportKind.FeatureSet, MsiEz120Packets.Colour(c)) != TxResult.Ok)
				{
					_shadow = null;
				}
				else
				{
					_shadow = c;
				}
			}
			return;
		}
		_shadow = null;
		if (SendSequence(MsiEz120Packets.StaticSequence(c, mask)))
		{
			_mode = Mode.Static;
			_mask = mask;
			_shadow = c;
		}
	}

	private bool ApplyPremium(RgbPremIntent p)
	{
		bool flag;
		switch (p.Motion)
		{
		case "siren_s":
		case "siren_g":
		case "beat":
		case "beat_s":
		case "music":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return false;
		}
		byte bright = MsiEz120Packets.BrightByte(p.Bright);
		byte speed = MsiEz120Packets.SpeedByte(p.Speed);
		Rgb8[] array = ((p.Palette.Length != 0) ? p.Palette : new Rgb8[1] { MsiEz120Packets.EffectColour });
		if (p.Bright <= 0)
		{
			SetColour(Rgb8.Black, Allow);
			return true;
		}
		switch (p.Motion)
		{
		case "chase":
		case "chase_s":
		case "chase_g":
		case "spin":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			Rgb8 rgb = array[0];
			SetHw(11, speed, bright, Allow, MsiEz120Packets.Colour4(rgb, rgb, rgb, rgb));
			return true;
		}
		Rgb8[] array2 = MsiEz120Packets.HubPalette(p.Id, array);
		SetHw(6, speed, bright, Allow, MsiEz120Packets.Colour4(array2[0], array2[1], array2[2], array2[3]));
		return true;
	}

	private void SetHw(byte mode, byte speed, byte bright, int mask, byte[]? colourRow)
	{
		byte[] array = colourRow ?? MsiEz120Packets.Colour(MsiEz120Packets.EffectColour);
		if (_mode == Mode.Hw)
		{
			(byte Mode, byte Speed, byte Bright) hw = _hw;
			byte item = hw.Mode;
			byte item2 = hw.Speed;
			byte item3 = hw.Bright;
			byte b = mode;
			byte b2 = speed;
			byte b3 = bright;
			if (item == b && item2 == b2 && item3 == b3 && _mask == mask && _hwRow != null && _hwRow.AsSpan().SequenceEqual(array))
			{
				return;
			}
		}
		_shadow = null;
		if (SendSequence(MsiEz120Packets.HwSequence(mode, speed, bright, mask, array)))
		{
			_mode = Mode.Hw;
			_hw = (Mode: mode, Speed: speed, Bright: bright);
			_mask = mask;
			_hwRow = array;
		}
	}

	private bool SendSequence(byte[][] seq)
	{
		_mode = Mode.Unknown;
		for (int i = 0; i < seq.Length; i++)
		{
			if (i > 0)
			{
				_ctx.Clock.Sleep(46);
			}
			if (_port.Send(HidReportKind.FeatureSet, seq[i]) != TxResult.Ok)
			{
				return false;
			}
		}
		return true;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_mode = Mode.Unknown;
		_shadow = null;
	}

	public void Close()
	{
		_closed = true;
		_port.Close();
	}
}
