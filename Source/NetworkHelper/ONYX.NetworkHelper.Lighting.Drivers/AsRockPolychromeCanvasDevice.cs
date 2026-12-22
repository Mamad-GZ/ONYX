using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class AsRockPolychromeCanvasDevice : IRgbDevice, IRgbPortControl, IRgbFrameDropSource, IRgbFrameOutcomeSource
{
	private readonly HidPort _port;

	private readonly AsRockPolychromeUsbZone[] _layout;

	private readonly IRgbClock _clock;

	private Rgb8[]? _shadow;

	private RgbFrameOutcome _outcome;

	private long _retryAt = -1L;

	private int _failures;

	private bool _verify;

	public string Id => _port.DeviceId;

	public RgbFamily Family => RgbFamily.AsRockPolychromeUsb;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "asrock";

	public string Name { get; }

	public string FieldLine { get; }

	public RgbDeviceCaps Caps { get; } = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	public IReadOnlyList<RgbZone> Zones { get; }

	public IRgbPortControl Port => this;

	public DeviceHealthState Health => _port.Health;

	internal AsRockPolychromeCanvasDevice(HidPort port, AsRockPolychromeUsbZone[] layout, string name, IRgbClock clock)
	{
		_port = port;
		_layout = layout.ToArray();
		_clock = clock;
		Name = new string((from c in name.Take(64)
			select (c < ' ' || c > '~') ? '_' : c).ToArray());
		int argb = 0;
		Zones = layout.Select((AsRockPolychromeUsbZone z) =>
		{
			byte slot = z.Slot;
			bool flag = (((uint)(slot - 2) <= 1u || slot == 7) ? true : false);
			RgbGroup rgbGroup = (flag ? RgbGroup.Argb : RgbGroup.Mb);
			byte slot2 = z.Slot;
			bool flag2 = (((uint)(slot2 - 2) <= 1u || slot2 == 7) ? true : false);
			RgbZoneKind kind = (flag2 ? RgbZoneKind.ArgbHeader : ((z.Slot < 2) ? RgbZoneKind.Rgb12vHeader : RgbZoneKind.MbStrip));
			byte slot3 = z.Slot;
			bool flag3 = (((uint)(slot3 - 2) <= 1u || slot3 == 7) ? true : false);
			return new RgbZone(rgbGroup, kind, flag3 ? argb++ : z.Slot, z.DeviceLedCount);
		}).ToArray();
		FieldLine = "asrock_usb pid=01A2 mode=canvas per_led=1 admission=current_direct_twice rg_swap=00 leds=" + string.Join(",", layout.Select((AsRockPolychromeUsbZone z) => z.DeviceLedCount)) + " firmware=not_queried config_writes=0 save_commands=0 persistence=not_measured physical_result=not_observed";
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

	public bool TakeFrameDrop(out long at)
	{
		at = _retryAt;
		_retryAt = -1L;
		return at >= 0;
	}

	public void Apply(RgbOutput output)
	{
		_outcome = RgbFrameOutcome.Failed;
		int num = Zones.Sum((RgbZone z) => z.LedCount);
		Rgb8[] array = ((output.Kind == RgbOutputKind.Off) ? new Rgb8[num] : output.Frame);
		RgbOutputKind kind = output.Kind;
		bool flag = (uint)kind <= 1u;
		if (!flag || array.Length != num)
		{
			return;
		}
		if (_verify)
		{
			TxResult txResult = VerifyCurrentMode();
			if (txResult != TxResult.Ok)
			{
				_outcome = txResult switch
				{
					TxResult.RateLimited => RgbFrameOutcome.Deferred, 
					TxResult.Held => RgbFrameOutcome.Held, 
					_ => RgbFrameOutcome.Failed, 
				};
				if ((uint)(txResult - 9) <= 1u)
				{
					_retryAt = _clock.NowMs + 250;
				}
				else
				{
					_retryAt = _clock.NowMs + 1000;
					if (++_failures >= 3)
					{
						_port.MarkLost();
						_retryAt = -1L;
					}
				}
				RgbLog.Once("asrock_canvas:recheck:" + Id + ":" + txResult, "asrock_canvas id=" + Id + " result=current_direct_not_verified tx=" + txResult.ToString() + " colour_writes=0 cache=not_committed");
				return;
			}
		}
		if (_shadow != null && _shadow.AsSpan().SequenceEqual(array))
		{
			_outcome = RgbFrameOutcome.CompletedUnchanged;
			return;
		}
		int num2 = 0;
		byte[][] array2 = AsRockPolychromeCanvas.Packets(_layout, array);
		foreach (byte[] array3 in array2)
		{
			TxResult txResult2 = _port.Send(HidReportKind.Output, array3);
			if (txResult2 == TxResult.Ok)
			{
				byte[] array4 = new byte[_port.Info.InputLen];
				txResult2 = _port.ReadMatching(array4, (ReadOnlySpan<byte> r) => AsRockPolychromeUsbProtocol.TryPayload(r, 16, byte.MaxValue, 1, out var _), 350, 8, out var _);
			}
			if (txResult2 != TxResult.Ok)
			{
				_outcome = ((num2 > 0) ? RgbFrameOutcome.Partial : (txResult2 switch
				{
					TxResult.RateLimited => RgbFrameOutcome.Deferred, 
					TxResult.Held => RgbFrameOutcome.Held, 
					_ => RgbFrameOutcome.Failed, 
				}));
				if ((uint)(txResult2 - 9) <= 1u)
				{
					_retryAt = _clock.NowMs + 250;
				}
				else if (++_failures >= 3)
				{
					_retryAt = -1L;
					_port.MarkLost();
				}
				else
				{
					_retryAt = _clock.NowMs + 1000;
				}
				RgbLog.Once("asrock_canvas:" + Id + ":" + txResult2, "asrock_canvas id=" + Id + " result=" + txResult2.ToString() + " chunks_ack=" + num2 + " cache=not_committed physical_result=not_observed");
				return;
			}
			num2++;
		}
		_failures = 0;
		_retryAt = -1L;
		_shadow = array.ToArray();
		_outcome = RgbFrameOutcome.CompletedChanged;
	}

	private TxResult VerifyCurrentMode()
	{
		for (int i = 0; i < 2; i++)
		{
			TxResult txResult = Read(AsRockPolychromeUsbProtocol.Query(2), 8, out var data);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			txResult = Read(AsRockPolychromeUsbProtocol.Query(3), 1, out var data2);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			txResult = Read(AsRockPolychromeUsbProtocol.Query(1), 1, out var data3);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			if (data2[0] != 0 || !AsRockPolychromeUsbFamily.TryLayout(data, 0, data3[0], out AsRockPolychromeUsbZone[] zones, out string _) || !zones.SequenceEqual(_layout))
			{
				return TxResult.ShapeRefused;
			}
			AsRockPolychromeUsbZone[] layout = _layout;
			foreach (AsRockPolychromeUsbZone asRockPolychromeUsbZone in layout)
			{
				txResult = Read(AsRockPolychromeUsbProtocol.QueryZone(asRockPolychromeUsbZone.Slot), 6, out var data4);
				if (txResult != TxResult.Ok)
				{
					return txResult;
				}
				byte b = data4[0];
				if ((b != 15 && b != 227) || 1 == 0)
				{
					return TxResult.ShapeRefused;
				}
			}
		}
		_verify = false;
		return TxResult.Ok;
		TxResult Read(byte[] packet, int size, out byte[] reference)
		{
			reference = Array.Empty<byte>();
			TxResult txResult2 = _port.Send(HidReportKind.Output, packet);
			if (txResult2 != TxResult.Ok)
			{
				return txResult2;
			}
			byte[] array = new byte[_port.Info.InputLen];
			txResult2 = _port.ReadMatching(array, (ReadOnlySpan<byte> r) => AsRockPolychromeUsbProtocol.TryPayload(r, packet[1], packet[3], size, out var _), 350, 8, out var count);
			if (txResult2 != TxResult.Ok)
			{
				return txResult2;
			}
			if (!AsRockPolychromeUsbProtocol.TryPayload(array.AsSpan(0, count), packet[1], packet[3], size, out var offset))
			{
				return TxResult.ShapeRefused;
			}
			reference = array.AsSpan(offset, size).ToArray();
			return TxResult.Ok;
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		_shadow = null;
		_verify = true;
		_retryAt = -1L;
	}

	public void Close()
	{
		_port.Close();
	}
}
