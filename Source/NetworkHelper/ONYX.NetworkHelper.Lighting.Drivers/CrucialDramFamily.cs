using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class CrucialDramFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult
{
	private readonly Dictionary<byte, SmbusDeviceHandle> _handles = new Dictionary<byte, SmbusDeviceHandle>();

	private readonly HashSet<byte> _rejected = new HashSet<byte>();

	private readonly HashSet<byte> _failed = new HashSet<byte>();

	private readonly object _sync = new object();

	internal static readonly RgbDeviceCaps DeviceCaps = new RgbDeviceCaps(RgbClass.SmbusRam, RgbHwModes.None, 4, HwSpeed: false, HwBrightness: false, PreferHwForFree: false);

	public RgbFamily Family => RgbFamily.CrucialDram;

	public string? LastAbort { get; private set; }

	public bool PreGate(RgbPlatformFacts facts, out string reason)
	{
		return CrucialDram.Gate(facts?.Smbios, out reason);
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext context)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || bus.Closed || bus.Generation != SmbusDimmGen.Ddr4Crucial || !PreGate(facts, out string _))
		{
			return Array.Empty<IRgbDevice>();
		}
		List<IRgbDevice> list = new List<IRgbDevice>();
		using GuardedSmbus.DetectionScope detectionScope = bus.BeginDetectionScope(context.CanDetectRam);
		if (!detectionScope.Allowed)
		{
			LastAbort = "held";
			return list;
		}
		try
		{
			lock (_sync)
			{
				byte[] addresses = CrucialDram.Addresses;
				for (int i = 0; i < addresses.Length; i++)
				{
					byte b = addresses[i];
					if (!detectionScope.Allowed)
					{
						LastAbort = "held";
						break;
					}
					if (Enumerable.Count(_handles.Values, (SmbusDeviceHandle h) => h.Promoted) >= facts.Smbios.Memory.Count)
					{
						break;
					}
					Func<bool>? gpuDeferred = context.GpuDeferred;
					if (gpuDeferred != null && gpuDeferred())
					{
						LastAbort = "gpu_busy";
						break;
					}
					if (_handles.TryGetValue(b, out SmbusDeviceHandle value))
					{
						DeviceHealthState health = value.Health;
						if ((uint)(health - 3) <= 1u)
						{
							_failed.Add(b);
						}
						if (value.Promoted)
						{
							continue;
						}
						if (!bus.HasPermit(b))
						{
							_handles.Remove(b);
							value = null;
						}
					}
					if (_failed.Contains(b) || _rejected.Contains(b))
					{
						continue;
					}
					SmbusDeviceHandle smbusDeviceHandle = value;
					TxResult txResult;
					if (smbusDeviceHandle == null)
					{
						txResult = Signature(bus, b, out var match);
						if (!detectionScope.Allowed)
						{
							LastAbort = "held";
							break;
						}
						if (txResult == TxResult.Nack)
						{
							continue;
						}
						if (txResult != TxResult.Ok)
						{
							LastAbort = txResult.ToString().ToLowerInvariant();
							break;
						}
						if (!detectionScope.Allowed)
						{
							LastAbort = "held";
							break;
						}
						if (!match)
						{
							Reject(b, "signature");
							continue;
						}
						try
						{
							smbusDeviceHandle = bus.Bind(b, CrucialDramPolicy.Identity, DeviceCaps, CrucialDram.Id(b));
						}
						catch (InvalidOperationException) when (detectionScope.Cancelled)
						{
							LastAbort = "held";
							break;
						}
						_handles[b] = smbusDeviceHandle;
					}
					txResult = ReadText(smbusDeviceHandle, 4133, out string text);
					if (!detectionScope.Allowed)
					{
						LastAbort = "held";
						break;
					}
					if (txResult != TxResult.Ok)
					{
						LastAbort = txResult.ToString().ToLowerInvariant();
						break;
					}
					if (text != "Micron")
					{
						txResult = ReadText(smbusDeviceHandle, 4144, out text);
						if (!detectionScope.Allowed)
						{
							LastAbort = "held";
							break;
						}
						if (txResult != TxResult.Ok)
						{
							LastAbort = txResult.ToString().ToLowerInvariant();
							break;
						}
					}
					if (!detectionScope.Allowed)
					{
						LastAbort = "held";
						break;
					}
					if (text != "Micron")
					{
						bus.RemovePermit(b);
						_handles.Remove(b);
						Reject(b, "not_micron");
						continue;
					}
					txResult = ReadText(smbusDeviceHandle, 4096, out string text2);
					if (!detectionScope.Allowed)
					{
						LastAbort = "held";
						break;
					}
					if (txResult != TxResult.Ok)
					{
						LastAbort = txResult.ToString().ToLowerInvariant();
						break;
					}
					string text3 = "crucial " + CrucialDram.Id(b) + " addr=0x" + b.ToString("X2") + " identity=signature+Micron version=" + text2 + " leds=8 state=driven remap=disabled";
					if (!smbusDeviceHandle.TryPromote(CrucialDramPolicy.Direct))
					{
						LastAbort = "held";
						break;
					}
					list.Add(new CrucialDramDevice(smbusDeviceHandle, text3));
					RgbLog.Once("crucial:identity:" + b, text3);
				}
			}
			int num = Enumerable.Count(_handles.Values, (SmbusDeviceHandle h) => h.Promoted);
			RgbLog.Once("crucial:mapped:" + num, "crucial: mapped_detected=" + num + " expected_modules=" + facts.Smbios.Memory.Count + " state=" + ((num == facts.Smbios.Memory.Count) ? "mapped_ready" : "identity_needed") + " default_address=0x27 default_action=deferred additional_default_io=0");
			RgbLog.Once("crucial:no-remap", "crucial: mapped-address discovery only; default 0x27 remap disabled; unmapped modules need controller identity evidence before enabling shared-address remapping");
			string lastAbort = LastAbort;
			if (lastAbort != null)
			{
				RgbLog.Once("crucial:abort:" + lastAbort, "crucial: incomplete discovery reason=" + lastAbort + "; absence not established");
			}
			return list;
		}
		finally
		{
			if (detectionScope.Cancelled)
			{
				lock (_sync)
				{
					byte[] addresses = (from p in _handles
						where !p.Value.Promoted
						select p.Key).ToArray();
					foreach (byte b2 in addresses)
					{
						DeviceHealthState health = _handles[b2].Health;
						if ((uint)(health - 3) <= 1u)
						{
							_failed.Add(b2);
						}
						bus.RemovePermit(b2);
						_handles.Remove(b2);
					}
				}
			}
		}
	}

	private void Reject(byte address, string reason)
	{
		_rejected.Add(address);
		RgbLog.Once("crucial:reject:" + address, "crucial: address=0x" + address.ToString("X2") + " rejected=" + reason + "; no colour or remap writes");
	}

	private static TxResult Signature(GuardedSmbus bus, byte address, out bool match)
	{
		match = true;
		for (int i = 160; i <= 175; i++)
		{
			TxResult txResult = bus.Probe.ReadByteData(address, (byte)i, out var value);
			if (txResult != TxResult.Ok)
			{
				return txResult;
			}
			if (value != i - 160)
			{
				match = false;
				return TxResult.Ok;
			}
		}
		return TxResult.Ok;
	}

	private static TxResult ReadText(SmbusDeviceHandle handle, ushort register, out string text)
	{
		byte[] array = new byte[16];
		for (int i = 0; i < array.Length; i += 2)
		{
			TxResult txResult = handle.Execute(CrucialDram.Read((ushort)(register + i), (ushort)(register + i + 1)), array.AsSpan(i, 2));
			if (txResult != TxResult.Ok)
			{
				text = "";
				return txResult;
			}
		}
		int num = Array.IndexOf(array, (byte)0);
		if (num < 0)
		{
			num = array.Length;
		}
		text = new string((from b in array.Take(num)
			select (char)((b < 33 || b > 126) ? 63 : b)).ToArray());
		return TxResult.Ok;
	}

	public void BeginBusSession()
	{
		lock (_sync)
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
}
