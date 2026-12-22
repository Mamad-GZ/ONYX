using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class LegacyCorsairDramFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult
{
	private static readonly Regex CmrPart = new Regex("^CMR\\d{1,3}GX4M[1248][A-Z]\\d{4}C\\d{2}(?:W)?$", RegexOptions.CultureInvariant);

	private readonly Dictionary<byte, SmbusDeviceHandle> _handles = new Dictionary<byte, SmbusDeviceHandle>();

	private readonly HashSet<byte> _rejected = new HashSet<byte>();

	private readonly HashSet<byte> _failed = new HashSet<byte>();

	public RgbFamily Family => RgbFamily.LegacyCorsairDram;

	public string? LastAbort { get; private set; }

	public static bool IsPopulationSupported(SmbiosInfo? smbios)
	{
		string reason;
		return Gate(smbios, out reason);
	}

	public static string? SmbiosClass(SmbiosInfo? smbios)
	{
		if (!IsPopulationSupported(smbios))
		{
			return null;
		}
		return "corsair_legacy_ddr4";
	}

	public bool PreGate(RgbPlatformFacts facts, out string reason)
	{
		return Gate(facts?.Smbios, out reason);
	}

	private static bool Gate(SmbiosInfo? smbios, out string reason)
	{
		IReadOnlyList<SmbiosMemory> readOnlyList = smbios?.Memory;
		bool flag = readOnlyList == null;
		if (!flag)
		{
			int count = readOnlyList.Count;
			bool flag2 = ((count < 1 || count > 8) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			reason = "unknown";
			return false;
		}
		if (!readOnlyList.Any((SmbiosMemory m) => IsRgbPart(m.PartNumber)))
		{
			reason = "no_legacy_corsair";
			return false;
		}
		if (!readOnlyList.All((SmbiosMemory m) => m.MemoryType == 26 && m.FormFactor == 9))
		{
			reason = "not_desktop_ddr4";
			return false;
		}
		if (!readOnlyList.All((SmbiosMemory m) => IsRgbPart(m.PartNumber) && CorsairDramFamily.ManufacturerMatches(m.Manufacturer)))
		{
			reason = "mixed_or_manufacturer";
			return false;
		}
		reason = "ok";
		return true;
	}

	public static bool IsRgbPart(string? part)
	{
		return CmrPart.IsMatch((part ?? "").Trim().Trim('\0').Trim()
			.ToUpperInvariant());
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || ctx == null || !PreGate(facts, out string _) || bus.Generation != SmbusDimmGen.Ddr4 || bus.Closed)
		{
			return Array.Empty<IRgbDevice>();
		}
		List<IRgbDevice> list = new List<IRgbDevice>();
		using GuardedSmbus.DetectionScope detectionScope = bus.BeginDetectionScope(ctx.CanDetectRam);
		if (!detectionScope.Allowed)
		{
			LastAbort = "held";
			return list;
		}
		for (byte b = 88; b <= 95; b++)
		{
			if (_handles.TryGetValue(b, out SmbusDeviceHandle value))
			{
				DeviceHealthState health = value.Health;
				if ((uint)(health - 3) <= 1u)
				{
					_failed.Add(b);
				}
			}
			else if (!_failed.Contains(b) && !_rejected.Contains(b))
			{
				bool flag = true;
				for (int i = 0; (i < 2) & flag; i++)
				{
					for (int j = 160; j <= 175; ctx.Clock.Sleep(15), j++)
					{
						TxResult txResult = bus.Probe.ReadByteData(b, (byte)j, out var value2);
						if (!detectionScope.Allowed)
						{
							LastAbort = "held";
							return list;
						}
						switch (txResult)
						{
						case TxResult.Nack:
							flag = false;
							break;
						default:
							LastAbort = txResult.ToString().ToLowerInvariant();
							return list;
						case TxResult.Ok:
							if (!detectionScope.Allowed)
							{
								LastAbort = "held";
								return list;
							}
							if (value2 == 186)
							{
								continue;
							}
							_rejected.Add(b);
							flag = false;
							break;
						}
						break;
					}
				}
				if (flag)
				{
					if (!detectionScope.Allowed)
					{
						LastAbort = "held";
						return list;
					}
					string text = LegacyCorsairDramDevice.DeviceIdFor(b);
					SmbusDeviceHandle smbusDeviceHandle;
					try
					{
						smbusDeviceHandle = bus.Bind(b, LegacyCorsairDramReadPolicy.Instance, LegacyCorsairDramDevice.DeviceCaps, text);
					}
					catch (InvalidOperationException)
					{
						LastAbort = (detectionScope.Cancelled ? "held" : "bind");
						return list;
					}
					if (!detectionScope.Allowed)
					{
						LastAbort = "held";
						return list;
					}
					_handles[b] = smbusDeviceHandle;
					detectionScope.Retain(smbusDeviceHandle);
					string text2 = "legacy-corsair " + text + " addr=0x" + b.ToString("X2") + " signature=BAx16-repeated leds=1 state=readonly:persistence_unverified writes=0";
					RgbLog.Once("legacy-corsair:" + text, text2);
					list.Add(new LegacyCorsairDramDevice(smbusDeviceHandle, text2));
				}
			}
		}
		return list;
	}

	public void BeginBusSession()
	{
		foreach (KeyValuePair<byte, SmbusDeviceHandle> handle in _handles)
		{
			DeviceHealthState health = handle.Value.Health;
			if ((uint)(health - 3) <= 1u)
			{
				_failed.Add(handle.Key);
			}
		}
		_handles.Clear();
	}
}
