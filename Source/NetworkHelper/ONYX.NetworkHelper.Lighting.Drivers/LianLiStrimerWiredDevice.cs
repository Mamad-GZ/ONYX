using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class LianLiStrimerWiredDevice(HidPort port, RgbDriverContext context, string product) : IRgbDevice, IRgbDeviceExtras, IRgbFrameOutcomeSource
{
	private Rgb8[]? _sentFrame;

	private RgbFrameOutcome _outcome;

	private bool _closed;

	public string Id => port.DeviceId;

	public string Name => "Lian Li Strimer Plus / Plus V2";

	public RgbFamily Family => RgbFamily.LianLiWired;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "lianli";

	public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 10, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: false, 100);

	public IReadOnlyList<RgbZone> Zones { get; } = (from i in Enumerable.Range(0, 12)
		select new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, i, LianLiStrimerWiredProtocol.Leds(i))).ToArray();

	public IRgbPortControl Port => port;

	public string FieldLine => "strimer_wired pid=A200 product=" + product.TrimEnd(' ') + " interface=1 usage=FF72:00A1 input_len=65 output_len=255 feature_len=7 attached_cables=unknown persistent_writes=0 physical_result=unverified completion_evidence=host_write";

	public RgbFanInfo? Fans => null;

	public IReadOnlyList<string> NamedZones => Array.Empty<string>();

	internal int GpuLanes => LianLiStrimerWiredProtocol.GpuLanes(context.OptFor("strimer", "gpu"));

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
		bool flag = _closed;
		if (!flag)
		{
			DeviceHealthState health = port.Health;
			bool flag2 = (uint)(health - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		RgbOutputKind kind = output.Kind;
		flag = (uint)kind <= 1u;
		if (!flag || (output.Kind == RgbOutputKind.Frame && output.Frame.Length != 282))
		{
			return;
		}
		int gpuLanes = GpuLanes;
		int num = 6 + gpuLanes;
		int num2 = 120 + gpuLanes * 27;
		Rgb8[] array = ((output.Kind == RgbOutputKind.Off) ? new Rgb8[num2] : output.Frame.AsSpan(0, num2).ToArray());
		if (_sentFrame != null && _sentFrame.AsSpan().SequenceEqual(array))
		{
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		_sentFrame = null;
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			int num4 = LianLiStrimerWiredProtocol.Leds(i);
			if (!Send(LianLiStrimerWiredProtocol.Colours(i, array.AsSpan(num3, num4))) || !Send(LianLiStrimerWiredProtocol.Direct(i)))
			{
				return;
			}
			num3 += num4;
		}
		if (Send(LianLiStrimerWiredProtocol.Latch(num)))
		{
			_sentFrame = array;
			_outcome = RgbFrameOutcome.CompletedChanged;
		}
	}

	private bool Send(byte[] report)
	{
		TxResult txResult = port.Send(HidReportKind.Output, report);
		if (txResult != TxResult.Ok)
		{
			if (_outcome != RgbFrameOutcome.Partial && txResult == TxResult.Held)
			{
				_outcome = RgbFrameOutcome.Held;
			}
			return false;
		}
		_outcome = RgbFrameOutcome.Partial;
		return true;
	}

	public void Reinit(RgbReinitReason reason)
	{
		_sentFrame = null;
		_outcome = RgbFrameOutcome.Unknown;
	}

	public void Close()
	{
		_closed = true;
		port.Close();
	}
}
