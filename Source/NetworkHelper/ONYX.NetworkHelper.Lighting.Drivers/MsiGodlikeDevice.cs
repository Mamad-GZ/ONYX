using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class MsiGodlikeDevice : IRgbDevice, IRgbDeviceExtras, IRgbFrameOutcomeSource
{
	internal static readonly RgbDeviceCaps DeviceCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Rainbow, 15, HwSpeed: true, HwBrightness: false, PreferHwForFree: false);

	private const int ConfigGapMs = 250;

	private readonly HidPort _port;

	private readonly RgbDriverContext _ctx;

	private readonly byte[] _base;

	private readonly RgbZone[] _zones;

	private readonly int _aioLeds;

	private bool _hand;

	private byte[]? _shadow50;

	private byte[]? _shadow51;

	private long _last50Ms = long.MinValue;

	private bool _closed;

	private RgbFrameOutcome _outcome;

	private int _acceptedOutputWrites;

	private bool _configDeferred;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.MysticLight;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "msi";

	public string Name { get; }

	public RgbDeviceCaps Caps => DeviceCaps;

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	public RgbFanInfo? Fans => null;

	public IReadOnlyList<string> NamedZones { get; } = MsiGodlikePackets.BoardZones.Select(((string Key, int Row) z) => z.Key).ToArray();

	internal MsiGodlikeDevice(HidPort port, RgbDriverContext ctx, string id, string name, byte[] baseCfg, string fieldLine)
	{
		_port = port;
		_ctx = ctx;
		_base = (byte[])baseCfg.Clone();
		Id = id;
		Name = name;
		FieldLine = fieldLine;
		_aioLeds = ctx.ArgbLedsFor(id, 0, 60);
		_zones = new RgbZone[4]
		{
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 0, 1),
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 1, 1),
			new RgbZone(RgbGroup.Mb, RgbZoneKind.MbStrip, 2, 1),
			new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 0, _aioLeds)
			{
				MaxLeds = 60
			}
		};
	}

	private bool ZoneOn(int i)
	{
		return _ctx.OptFor(Id, "z:" + MsiGodlikePackets.BoardZones[i].Key) != "off";
	}

	private Rgb8 Board(int i, Rgb8 c)
	{
		if (!ZoneOn(i))
		{
			return Rgb8.Black;
		}
		return c;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
		_acceptedOutputWrites = 0;
		_configDeferred = false;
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
		if (!_hand)
		{
			if (_port.Send(HidReportKind.Output, MsiGodlikePackets.Handshake) != TxResult.Ok)
			{
				return;
			}
			_hand = true;
		}
		bool flag3 = false;
		try
		{
			switch (output.Kind)
			{
			case RgbOutputKind.Off:
				flag3 = Config(MsiGodlikePackets.Zones(_base, Rgb8.Black, Rgb8.Black, Rgb8.Black, Rgb8.Black), streaming: false);
				_shadow51 = null;
				break;
			case RgbOutputKind.Frame:
				flag3 = ApplyFrame(output.Frame, output.Streaming);
				break;
			case RgbOutputKind.Hw:
				flag3 = ApplyHw(output.Hw);
				break;
			}
		}
		finally
		{
			ref RgbFrameOutcome outcome = ref _outcome;
			RgbFrameOutcome rgbFrameOutcome;
			if (flag3)
			{
				rgbFrameOutcome = ((_acceptedOutputWrites > 0) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
			}
			else if (_acceptedOutputWrites > 0)
			{
				rgbFrameOutcome = RgbFrameOutcome.Partial;
			}
			else
			{
				rgbFrameOutcome = (_configDeferred ? RgbFrameOutcome.Deferred : RgbFrameOutcome.Failed);
			}
			outcome = rgbFrameOutcome;
		}
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	private bool ApplyFrame(Rgb8[] frame, bool streaming)
	{
		if (frame.Length != 3 + _aioLeds)
		{
			RgbLog.Once("godlike:frame:" + Id, "godlike frame of " + frame.Length + " leds on " + Id);
			return false;
		}
		byte[] array = MsiGodlikePackets.Zones(_base, null, Board(0, frame[0]), Board(1, frame[1]), Board(2, frame[2]));
		bool flag = !Same(array, _shadow50);
		bool flag2 = true;
		if (flag)
		{
			flag2 = Config(array, streaming);
			if (!flag2 && _shadow50 == null)
			{
				return false;
			}
		}
		byte[] array2 = MsiGodlikePackets.Frame51(frame.AsSpan(3));
		if (Same(array2, _shadow51))
		{
			return flag2;
		}
		if (_port.Send(HidReportKind.FeatureSet, array2) == TxResult.Ok)
		{
			_shadow51 = array2;
			_acceptedOutputWrites++;
			return flag2;
		}
		_shadow51 = null;
		return false;
	}

	private bool ApplyHw(RgbHwIntent[] hw)
	{
		if (hw.Length != _zones.Length)
		{
			RgbLog.Once("godlike:hw:" + Id, "godlike hw size " + hw.Length + " != " + _zones.Length);
			return false;
		}
		_shadow51 = null;
		RgbHwIntent rgbHwIntent = hw.FirstOrDefault((RgbHwIntent h) =>
		{
			HwMode mode2 = h.Mode;
			return (uint)(mode2 - 3) <= 1u;
		});
		HwMode mode = rgbHwIntent.Mode;
		if ((uint)(mode - 3) <= 1u)
		{
			byte speed = (byte)((rgbHwIntent.Speed >= 34) ? 3 : 0);
			return Config(MsiGodlikePackets.Rainbow(_base, speed, hw[3].Mode != HwMode.Off, hw[0].Mode != HwMode.Off && ZoneOn(0), hw[1].Mode != HwMode.Off && ZoneOn(1), hw[2].Mode != HwMode.Off && ZoneOn(2)), streaming: false);
		}
		return Config(MsiGodlikePackets.Zones(_base, C(3), Board(0, C(0)), Board(1, C(1)), Board(2, C(2))), streaming: false);
		Rgb8 C(int z)
		{
			if (hw[z].Mode != HwMode.Off)
			{
				return hw[z].Color.ScalePct(hw[z].Bright);
			}
			return Rgb8.Black;
		}
	}

	private bool Config(byte[] cfg, bool streaming)
	{
		if (Same(cfg, _shadow50))
		{
			return true;
		}
		long nowMs = _ctx.Clock.NowMs;
		if (_last50Ms != long.MinValue && nowMs - _last50Ms < 250)
		{
			if (streaming)
			{
				_configDeferred = true;
				return false;
			}
			_ctx.Clock.Sleep((int)(250 - (nowMs - _last50Ms)));
		}
		_last50Ms = _ctx.Clock.NowMs;
		if (_port.Send(HidReportKind.FeatureSet, cfg) != TxResult.Ok)
		{
			_shadow50 = null;
			return false;
		}
		_shadow50 = cfg;
		_acceptedOutputWrites++;
		return true;
	}

	private static bool Same(byte[] a, byte[]? b)
	{
		if (b != null)
		{
			return a.AsSpan().SequenceEqual(b);
		}
		return false;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_hand = false;
		_shadow50 = null;
		_shadow51 = null;
	}

	public void Close()
	{
		_closed = true;
		_port.Close();
	}
}
