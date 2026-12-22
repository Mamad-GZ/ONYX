using System;
using System.Collections.Generic;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LianLiBusyDevice : IRgbDevice, IRgbDeviceExtras, IRgbPortControl
{
	private static readonly RgbDeviceCaps BusyCaps = new RgbDeviceCaps(RgbClass.UsbDirect, RgbHwModes.None, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private static readonly RgbZone[] ZoneList = new RgbZone[1]
	{
		new RgbZone(RgbGroup.Argb, RgbZoneKind.ArgbHeader, 10, 1)
	};

	private readonly HoldGate _hold;

	private readonly Action _onFree;

	public string Id { get; }

	public RgbFamily Family => RgbFamily.LianLiWireless;

	public RgbBusKind Bus => RgbBusKind.Hid;

	public string Brand => "lianli";

	public string Name => "Lian Li Wireless";

	public RgbDeviceCaps Caps => BusyCaps;

	public IReadOnlyList<RgbZone> Zones => ZoneList;

	public IRgbPortControl Port => this;

	public string FieldLine { get; }

	public RgbFanInfo? Fans { get; } = new RgbFanInfo("lianli", 0, 0);

	public IReadOnlyList<string> NamedZones { get; } = Array.Empty<string>();

	public DeviceHealthState Health => DeviceHealthState.Identified;

	public int Freed { get; private set; }

	public LianLiBusyDevice(string id, RgbDriverContext ctx, Action onFree, string why)
	{
		Id = id;
		_hold = ctx.Hold;
		_onFree = onFree;
		FieldLine = "lianli id=" + id + " busy (" + why + ")";
	}

	public bool BeginBurst(long revision)
	{
		return _hold.TryBeginBurst(Id, revision);
	}

	public void EndBurst()
	{
	}

	public void Apply(RgbOutput output)
	{
	}

	public void Reinit(RgbReinitReason reason)
	{
		if ((reason == RgbReinitReason.ReOwn || reason == RgbReinitReason.Reenumerated) ? true : false)
		{
			Freed++;
			_onFree();
		}
	}

	public void Close()
	{
	}
}
