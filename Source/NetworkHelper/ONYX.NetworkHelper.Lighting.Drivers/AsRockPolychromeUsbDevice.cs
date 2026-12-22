using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AsRockPolychromeUsbDevice : IRgbDevice, IRgbPortControl, IRgbFrameDropSource, IRgbFrameOutcomeSource
{
	private readonly HidPort _port;

	private readonly AsRockPolychromeUsbZone[] _layout;

	private readonly IRgbClock _clock;

	private readonly byte[]?[] _shadow;

	private long _retryAt = -1L;

	private readonly int[] _replyFailures;

	private RgbFrameOutcome _outcome;

	public string Id => _port.DeviceId;

	public RgbFamily Family => RgbFamily.AsRockPolychromeUsb;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "asrock";

	public string Name { get; }

	public string FieldLine { get; }

	public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbZone, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 4, HwSpeed: true, HwBrightness: false, PreferHwForFree: true);

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => this;

	public DeviceHealthState Health => _port.Health;

	public AsRockPolychromeUsbDevice(HidPort port, AsRockPolychromeUsbZone[] layout, string name, string field, IRgbClock clock)
	{
		_port = port;
		_layout = layout;
		_clock = clock;
		_shadow = new byte[layout.Length][];
		_replyFailures = new int[layout.Length];
		Name = name;
		FieldLine = field;
		int argb = 0;
		Zones = layout.Select((AsRockPolychromeUsbZone z) =>
		{
			byte slot = z.Slot;
			return (((uint)(slot - 2) > 1u && slot != 7) || 1 == 0) ? new RgbZone((z.Slot < 2) ? RgbGroup.Argb : RgbGroup.Mb, (z.Slot < 2) ? RgbZoneKind.Rgb12vHeader : RgbZoneKind.MbStrip, z.Slot, 1) : new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, argb++, 1);
		}).ToArray();
	}

	public bool BeginBurst(long revision)
	{
		return _port.BeginBurst(revision);
	}

	public bool BeginBurst(RgbOutput output)
	{
		return _port.BeginBurst(output);
	}

	public void EndBurst()
	{
		_port.EndBurst();
	}

	public RgbFrameOutcome TakeFrameOutcome()
	{
		RgbFrameOutcome outcome = _outcome;
		_outcome = RgbFrameOutcome.Unknown;
		return outcome;
	}

	public bool TakeFrameDrop(out long retryAtMs)
	{
		retryAtMs = _retryAt;
		if (_retryAt < 0)
		{
			return false;
		}
		_retryAt = -1L;
		return true;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.CompletedUnchanged;
		int num = 0;
		for (int i = 0; i < _layout.Length; i++)
		{
			Rgb8 c = Rgb8.Black;
			byte mode = 0;
			byte speed = 224;
			if (output.Kind == RgbOutputKind.Frame)
			{
				mode = 1;
				if (i < output.Frame.Length)
				{
					c = output.Frame[i];
				}
			}
			else if (output.Kind == RgbOutputKind.Hw && i < output.Hw.Length)
			{
				RgbHwIntent rgbHwIntent = output.Hw[i];
				mode = AsRockPolychromeUsbProtocol.Mode(rgbHwIntent.Mode);
				speed = AsRockPolychromeUsbProtocol.Speed(rgbHwIntent.Speed);
				c = AsusAuraUsbPackets.Scale(rgbHwIntent.Color, rgbHwIntent.Bright);
				if (rgbHwIntent.Bright <= 0)
				{
					mode = 0;
					c = Rgb8.Black;
				}
			}
			AsRockPolychromeUsbZone z = _layout[i];
			byte[] array = AsRockPolychromeUsbProtocol.Colour(z.Slot, mode, speed, c, z.RgSwap);
			byte[] array2 = _shadow[i];
			if (array2 != null && array.SequenceEqual(array2))
			{
				continue;
			}
			TxResult txResult = _port.Send(HidReportKind.Output, array);
			if (txResult != TxResult.Ok)
			{
				if ((uint)(txResult - 9) <= 1u)
				{
					_retryAt = _clock.NowMs + 250;
				}
				_outcome = ((num > 0) ? RgbFrameOutcome.Partial : (txResult switch
				{
					TxResult.RateLimited => RgbFrameOutcome.Deferred, 
					TxResult.Held => RgbFrameOutcome.Held, 
					_ => RgbFrameOutcome.Failed, 
				}));
				Note(z.Slot, txResult, "send");
				break;
			}
			byte[] array3 = new byte[_port.Info.InputLen];
			txResult = _port.ReadMatching(array3, (ReadOnlySpan<byte> r) => AsRockPolychromeUsbProtocol.TryPayload(r, 16, z.Slot, 6, out var _), 350, 8, out var _);
			if (txResult != TxResult.Ok)
			{
				_outcome = ((num > 0) ? RgbFrameOutcome.Partial : (txResult switch
				{
					TxResult.RateLimited => RgbFrameOutcome.Deferred, 
					TxResult.Held => RgbFrameOutcome.Held, 
					_ => RgbFrameOutcome.Failed, 
				}));
				if ((uint)(txResult - 9) <= 1u)
				{
					_retryAt = _clock.NowMs + 250;
					Note(z.Slot, txResult, "reply_deferred");
					break;
				}
				if (++_replyFailures[i] >= 3)
				{
					_retryAt = -1L;
					_port.MarkLost();
				}
				else
				{
					_retryAt = _clock.NowMs + 1000;
				}
				Note(z.Slot, txResult, "reply");
				break;
			}
			_replyFailures[i] = 0;
			_shadow[i] = array;
			num++;
			_outcome = RgbFrameOutcome.CompletedChanged;
		}
	}

	private void Note(byte slot, TxResult tx, string phase)
	{
		RgbLog.Once("asrock_usb:apply:" + Id + ":" + slot + ":" + phase + ":" + tx, "asrock_usb device=" + Id + " slot=" + slot + " phase=" + phase + " result=" + tx.ToString() + " cache=not_committed physical_result=not_observed");
	}

	public void Reinit(RgbReinitReason reason)
	{
		Array.Clear(_shadow);
		_retryAt = -1L;
		Array.Clear(_replyFailures);
	}

	public void Close()
	{
		_port.Close();
	}
}
