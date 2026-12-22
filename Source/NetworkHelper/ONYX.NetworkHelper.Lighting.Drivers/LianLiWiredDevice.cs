using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class LianLiWiredDevice : IRgbDevice, IRgbDeviceExtras, IRgbFrameOutcomeSource
{
	private readonly HidPort _port;

	private readonly RgbDriverContext _ctx;

	private readonly bool _sl;

	private readonly int[] _counts;

	private readonly byte[][]?[] _shadows = new byte[4][][];

	private bool _initialized;

	private bool _closed;

	private RgbFrameOutcome _outcome;

	public string Id { get; }

	public string Name { get; }

	public RgbFamily Family => RgbFamily.LianLiWired;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "lianli";

	public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Rainbow, 15, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => _port;

	public string FieldLine { get; }

	public RgbFanInfo? Fans => null;

	public IReadOnlyList<string> NamedZones { get; } = Array.AsReadOnly(new string[4] { "ch1", "ch2", "ch3", "ch4" });

	internal LianLiWiredDevice(HidPort port, RgbDriverContext ctx, bool sl, string name, string fields)
	{
		LianLiWiredDevice lianLiWiredDevice = this;
		_port = port;
		_ctx = ctx;
		_sl = sl;
		Id = port.DeviceId;
		Name = name;
		FieldLine = fields;
		int max = (sl ? 4 : 96);
		_counts = Enumerable.Range(0, 4).Select((int h) =>
		{
			int num = 0;
			try
			{
				num = ctx.ArgbLeds?.Invoke(lianLiWiredDevice.Id, h) ?? 0;
			}
			catch
			{
			}
			return Math.Clamp((num > 0) ? num : max, 1, max);
		}).ToArray();
		FieldLine = fields + " configured_points=" + string.Join(",", _counts) + " count_unit=" + (sl ? "fan_colour_point" : "led") + " physical_fan_count=unknown";
		Zones = _counts.Select((int n, int h) => new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, h, n)
		{
			MaxLeds = max
		}).ToArray();
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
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
		flag = (output.Kind == RgbOutputKind.Frame && output.Frame.Length != _counts.Sum()) || (output.Kind == RgbOutputKind.Hw && (output.Hw.Length != 4 || output.Hw.Any((RgbHwIntent h) =>
		{
			HwMode mode2 = h.Mode;
			bool flag5 = (((uint)mode2 <= 2u || mode2 == HwMode.Rainbow) ? true : false);
			return !flag5;
		})));
		if (!flag)
		{
			RgbOutputKind kind = output.Kind;
			bool flag2 = (uint)kind <= 2u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		int writes = 0;
		bool flag3 = false;
		try
		{
			if (_sl && !_initialized)
			{
				for (int num = 0; num < 4; num++)
				{
					if (!Send(LianLiWiredProtocol.Start(num, _counts[num], sl: true)))
					{
						return;
					}
				}
				if (!Send(LianLiWiredProtocol.IndependentSl()))
				{
					return;
				}
				_initialized = true;
			}
			int num2 = 0;
			for (int num3 = 0; num3 < 4; num3++)
			{
				bool flag4 = output.Kind == RgbOutputKind.Off || _ctx.OptFor(Id, "z:" + NamedZones[num3]) == "off";
				RgbHwIntent rgbHwIntent = ((output.Kind == RgbOutputKind.Hw) ? output.Hw[num3] : new RgbHwIntent(HwMode.Static, Rgb8.Black, 0, 100));
				Rgb8[] array = new Rgb8[_counts[num3]];
				if (!flag4 && output.Kind == RgbOutputKind.Frame)
				{
					output.Frame.AsSpan(num2, array.Length).CopyTo(array);
				}
				else
				{
					flag = !flag4;
					if (flag)
					{
						HwMode mode = rgbHwIntent.Mode;
						bool flag2 = (uint)(mode - 1) <= 1u;
						flag = flag2;
					}
					if (flag)
					{
						Array.Fill(array, rgbHwIntent.Color.ScalePct(rgbHwIntent.Bright));
					}
				}
				HwMode hwMode = ((!flag4 && rgbHwIntent.Mode != HwMode.Off) ? rgbHwIntent.Mode : HwMode.Off);
				int brightness = ((hwMode == HwMode.Rainbow) ? rgbHwIntent.Bright : 100);
				List<byte[]> list = new List<byte[]>();
				if (!_sl)
				{
					list.Add(LianLiWiredProtocol.Start(num3, (_counts[num3] + 15) / 16, sl: false));
				}
				list.Add(LianLiWiredProtocol.Colours(num3, array, _sl));
				list.Add(LianLiWiredProtocol.Mode(num3, hwMode, rgbHwIntent.Speed, brightness));
				num2 += array.Length;
				byte[][] array2 = list.ToArray();
				byte[][] array3 = _shadows[num3];
				if (array3 != null && array3.Length == array2.Length && array3.Zip(array2).All(((byte[] First, byte[] Second) tuple) => tuple.First.AsSpan().SequenceEqual(tuple.Second)))
				{
					continue;
				}
				byte[][] array4 = array2;
				foreach (byte[] p in array4)
				{
					if (!Send(p))
					{
						return;
					}
				}
				_shadows[num3] = array2;
			}
			flag3 = true;
		}
		finally
		{
			ref RgbFrameOutcome outcome = ref _outcome;
			RgbFrameOutcome rgbFrameOutcome;
			if (flag3)
			{
				rgbFrameOutcome = ((writes > 0) ? RgbFrameOutcome.CompletedChanged : RgbFrameOutcome.CompletedUnchanged);
			}
			else
			{
				rgbFrameOutcome = ((writes > 0) ? RgbFrameOutcome.Partial : RgbFrameOutcome.Failed);
			}
			outcome = rgbFrameOutcome;
		}
		bool Send(byte[] array5)
		{
			if (_port.Send(HidReportKind.Output, array5) != TxResult.Ok)
			{
				return false;
			}
			writes++;
			_ctx.Clock.Sleep(5);
			return true;
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		_initialized = false;
		Array.Clear(_shadows);
		_outcome = RgbFrameOutcome.Unknown;
	}

	public void Close()
	{
		_closed = true;
		_port.Close();
	}
}
