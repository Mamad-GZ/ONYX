using System;
using System.Collections.Generic;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class PatriotDramFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult
{
	private static readonly RgbDeviceCaps BindCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	private readonly object _sync = new object();

	private SmbusDeviceHandle? _handle;

	private bool _reported;

	private bool _failed;

	public RgbFamily Family => RgbFamily.PatriotDram;

	public string? LastAbort { get; private set; }

	public bool PreGate(RgbPlatformFacts facts, out string reason)
	{
		return PatriotDram.Gate(facts?.Smbios, out reason) != PatriotKind.None;
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || ctx == null)
		{
			return Array.Empty<IRgbDevice>();
		}
		PatriotKind patriotKind = PatriotDram.Gate(facts.Smbios, out string reason);
		if (patriotKind == PatriotKind.None)
		{
			RgbLog.Once("patriot:gate:" + reason, "patriot: detect skipped, smbios gate " + reason);
			return Array.Empty<IRgbDevice>();
		}
		if (bus.Generation != SmbusDimmGen.Ddr4 || bus.Closed)
		{
			return Array.Empty<IRgbDevice>();
		}
		lock (_sync)
		{
			SmbusDeviceHandle handle = _handle;
			bool flag;
			if (handle != null)
			{
				DeviceHealthState health = handle.Health;
				if ((uint)(health - 3) <= 1u)
				{
					flag = true;
					goto IL_0098;
				}
			}
			flag = false;
			goto IL_0098;
			IL_0098:
			if (flag)
			{
				_failed = true;
			}
			if (_failed || (_handle != null && _reported))
			{
				return Array.Empty<IRgbDevice>();
			}
		}
		using GuardedSmbus.DetectionScope detectionScope = bus.BeginDetectionScope(ctx.CanDetectRam);
		if (!detectionScope.Allowed)
		{
			LastAbort = "held";
			return Array.Empty<IRgbDevice>();
		}
		SmbusDeviceHandle smbusDeviceHandle;
		try
		{
			smbusDeviceHandle = bus.BindWithoutProbe(119, new PatriotPolicy(patriotKind), BindCaps, "ram:p77");
			if (!smbusDeviceHandle.TryPromote(new PatriotPolicy(patriotKind)))
			{
				LastAbort = "held";
				return Array.Empty<IRgbDevice>();
			}
		}
		catch (InvalidOperationException ex)
		{
			if (detectionScope.Cancelled)
			{
				LastAbort = "held";
			}
			RgbLog.Once("patriot:bind", "patriot: bind refused " + ex.Message);
			return Array.Empty<IRgbDevice>();
		}
		int count = facts.Smbios.Memory.Count;
		string text = "patriot ram:p77 kind=" + patriotKind.ToString() + " sticks=" + count + " identity=smbios presence=first-write";
		lock (_sync)
		{
			_handle = smbusDeviceHandle;
			_reported = true;
		}
		RgbLog.Once("patriot:bound", text);
		return new IRgbDevice[1]
		{
			new PatriotDramDevice(smbusDeviceHandle, patriotKind, count, text)
		};
	}

	public void BeginBusSession()
	{
		lock (_sync)
		{
			SmbusDeviceHandle handle = _handle;
			bool flag;
			if (handle != null)
			{
				DeviceHealthState health = handle.Health;
				if ((uint)(health - 3) <= 1u)
				{
					flag = true;
					goto IL_0030;
				}
			}
			flag = false;
			goto IL_0030;
			IL_0030:
			if (flag)
			{
				_failed = true;
			}
			_handle = null;
			_reported = false;
		}
	}
}
