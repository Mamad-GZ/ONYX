using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class CorsairDramDevice : IRgbDevice, IRgbPersistentFault
{
	public const string ReasonFirmwareUpdate = "fw_update";

	public const string ReasonProtocol = "protocol";

	public const string ReasonUnknownModel = "unknown_model";

	public const string ReasonDdr4Pid = "ddr4_pid";

	private readonly SmbusDeviceHandle _handle;

	private readonly CorsairDramModel _model;

	private readonly RgbZone[] _zones;

	private readonly object _sync = new object();

	private byte[]? _shadow;

	private bool _closed;

	private readonly bool _ddr5;

	private readonly int _frameSlots;

	private string? _fault;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.CorsairDram;

	public RgbBusKind Bus => RgbBusKind.Smbus;

	public string Brand => "corsair";

	public string Name { get; }

	public RgbDeviceCaps Caps { get; }

	public IReadOnlyList<RgbZone> Zones => _zones;

	public IRgbPortControl Port => _handle;

	public string FieldLine { get; }

	public int Slot { get; }

	public byte Address => _handle.Address;

	public int LedCount => _model.Leds;

	public bool Reverse => _model.Reverse;

	public string? Reason { get; }

	public CorsairDramInfo Info { get; }

	public byte FamilyByte { get; }

	public byte ProtocolRegister { get; }

	internal CorsairDramDevice(SmbusDeviceHandle handle, CorsairDramModel model, bool readOnly, string? reason, CorsairDramInfo info, byte familyByte, byte protocolReg, string fieldLine, bool ddr5 = false)
	{
		_handle = handle;
		_model = model;
		_ddr5 = ddr5;
		_frameSlots = (ddr5 ? 12 : model.Leds);
		Slot = SlotOf(handle.Address);
		Id = DeviceIdFor(handle.Address);
		Name = model.Name;
		Reason = (readOnly ? reason : null);
		Info = info;
		FamilyByte = familyByte;
		ProtocolRegister = protocolReg;
		Caps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 30, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, readOnly);
		_zones = new RgbZone[1]
		{
			new RgbZone(RgbGroup.Ram, RgbZoneKind.RamStick, Slot, model.Leds)
		};
		FieldLine = fieldLine;
	}

	public static string DeviceIdFor(byte addr7)
	{
		return "ram:" + SlotOf(addr7);
	}

	public static int SlotOf(byte addr7)
	{
		if (addr7 < 88)
		{
			return addr7 - 24;
		}
		return addr7 - 88;
	}

	public void Apply(RgbOutput output)
	{
		if (output == null || Caps.ReadOnly)
		{
			return;
		}
		lock (_sync)
		{
			bool flag = _closed;
			if (!flag)
			{
				DeviceHealthState health = _handle.Health;
				bool flag2 = (uint)(health - 1) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				return;
			}
			ReadOnlySpan<Rgb8> logical;
			switch (output.Kind)
			{
			case RgbOutputKind.Off:
				logical = ReadOnlySpan<Rgb8>.Empty;
				break;
			case RgbOutputKind.Frame:
				logical = output.Frame;
				break;
			default:
				RgbLog.Once("corsair:hw-output:" + Id, "corsair " + Id + ": unexpected hw output ignored");
				return;
			}
			byte[] array = CorsairDramFrames.Build(_frameSlots, _model.Reverse, logical);
			if (_shadow != null && array.AsSpan().SequenceEqual(_shadow.AsSpan()))
			{
				return;
			}
			TxResult txResult = _handle.Execute(CorsairDramFrames.ToBatch(array));
			if (txResult == TxResult.Ok)
			{
				_shadow = array;
				return;
			}
			flag = _ddr5 && txResult != TxResult.Nack;
			if (flag)
			{
				DeviceHealthState health = _handle.Health;
				bool flag2 = (uint)(health - 3) <= 1u;
				flag = flag2;
			}
			if (flag && _fault == null)
			{
				_fault = "io_" + txResult.ToString().ToLowerInvariant();
			}
		}
	}

	public string? TakeFault()
	{
		lock (_sync)
		{
			string fault = _fault;
			if (!string.IsNullOrEmpty(fault))
			{
				_fault = "";
				return fault;
			}
			return null;
		}
	}

	public void Reinit(RgbReinitReason reason)
	{
		lock (_sync)
		{
			_shadow = null;
		}
	}

	public void Close()
	{
		lock (_sync)
		{
			_closed = true;
			_shadow = null;
		}
	}
}
