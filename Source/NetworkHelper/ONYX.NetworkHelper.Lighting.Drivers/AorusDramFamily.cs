using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.NetworkHelper.Lighting.Host;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

public sealed class AorusDramFamily : ISmbusFamily, IRgbFamilyInfo, ISmbusSessionLatches, ISmbusPassResult
{
	public const byte Address = 103;

	private readonly object _sync = new object();

	private SmbusDeviceHandle? _handle;

	private bool _reported;

	private bool _failed;

	private bool _rejected;

	private static readonly HashSet<string> Parts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "GP-AR32C16S8K2HU416R", "GP-AR32C16S8K2HU416RD", "GP-ARS16G32", "GP-ARS16G32D" };

	public RgbFamily Family => RgbFamily.AorusDram;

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
		return "gigabyte_aorus_ddr4";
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
			bool flag2 = ((count < 1 || count > 4) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			reason = "unknown";
			return false;
		}
		if (!readOnlyList.Any((SmbiosMemory m) => Parts.Contains(Clean(m.PartNumber))))
		{
			reason = "no_aorus_rgb";
			return false;
		}
		if (!readOnlyList.All((SmbiosMemory m) => m.MemoryType == 26 && m.FormFactor == 9))
		{
			reason = "not_desktop_ddr4";
			return false;
		}
		if (!readOnlyList.All((SmbiosMemory m) => Parts.Contains(Clean(m.PartNumber)) && ManufacturerMatches(m.Manufacturer)))
		{
			reason = "mixed_or_manufacturer";
			return false;
		}
		reason = "ok";
		return true;
	}

	private static bool ManufacturerMatches(string? value)
	{
		switch (DramIdentity.Normalize(value))
		{
		case "gigabyte":
		case "gigabytetechnologycoltd":
		case "gigabytetechnologycoinc":
		case "aorus":
			return true;
		default:
			return false;
		}
	}

	private static string Clean(string? value)
	{
		return (value ?? "").Trim().Trim('\0').Trim();
	}

	public IReadOnlyList<IRgbDevice> Detect(GuardedSmbus bus, RgbPlatformFacts facts, RgbDriverContext ctx)
	{
		LastAbort = null;
		if (bus == null || (object)facts == null || ctx == null || !PreGate(facts, out string _) || bus.Generation != SmbusDimmGen.Ddr4Aorus || bus.Closed)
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
					goto IL_0067;
				}
			}
			flag = false;
			goto IL_0067;
			IL_0067:
			if (flag)
			{
				_failed = true;
			}
			if (_failed || _rejected || _reported)
			{
				return Array.Empty<IRgbDevice>();
			}
		}
		using GuardedSmbus.DetectionScope detectionScope = bus.BeginDetectionScope(ctx.CanDetectRam);
		try
		{
			if (!detectionScope.Allowed)
			{
				return Incomplete(TxResult.Held);
			}
			byte[] array = new byte[2] { 237, 235 };
			for (int i = 0; i < array.Length; i++)
			{
				byte reg = array[i];
				TxResult txResult = bus.Probe.ReadByteData(103, reg, out var _);
				if (!detectionScope.Allowed)
				{
					return Incomplete(TxResult.Held);
				}
				if (txResult != TxResult.Ok)
				{
					RgbLog.Once("aorus-dram:preselector:" + reg.ToString("X2"), "aorus-dram: identity_deferred stage=preselector-byte-probe addr=0x67 reg=0x" + reg.ToString("X2") + " result=" + txResult.ToString() + " selector_sent=false colour_writes=0");
					if (txResult == TxResult.Nack)
					{
						LastAbort = "preselector_probe_nack";
					}
					return Incomplete(txResult);
				}
			}
			SmbusDeviceHandle smbusDeviceHandle;
			try
			{
				smbusDeviceHandle = bus.Bind(103, AorusDramIdentityPolicy.Instance, AorusDramDevice.DeviceCaps, "ram:a67");
			}
			catch (InvalidOperationException)
			{
				LastAbort = (detectionScope.Cancelled ? "held" : "bind");
				return Array.Empty<IRgbDevice>();
			}
			lock (_sync)
			{
				_handle = smbusDeviceHandle;
			}
			Span<byte> span = stackalloc byte[4];
			Span<byte> span2 = stackalloc byte[4];
			TxResult txResult2 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.WriteByteData(225, 1), SmbusOp.ReadWordData(237), SmbusOp.ReadWordData(235)), span);
			if (!detectionScope.Allowed)
			{
				return Incomplete(TxResult.Held);
			}
			if (txResult2 != TxResult.Ok)
			{
				return Incomplete(txResult2);
			}
			txResult2 = smbusDeviceHandle.Execute(new SmbusBatch(SmbusOp.ReadWordData(237), SmbusOp.ReadWordData(235)), span2);
			if (!detectionScope.Allowed)
			{
				return Incomplete(TxResult.Held);
			}
			if (txResult2 != TxResult.Ok)
			{
				return Incomplete(txResult2);
			}
			if (!span.SequenceEqual(span2) || span[0] != 130 || span[1] != 50 || span[2] != 0 || span[3] != 8)
			{
				lock (_sync)
				{
					_rejected = true;
				}
				bus.RemovePermit(103);
				RgbLog.Once("aorus-dram:identity", "aorus-dram: 0x67 controller identity rejected first=" + Convert.ToHexString(span) + " second=" + Convert.ToHexString(span2) + " colour_writes=0");
				return Array.Empty<IRgbDevice>();
			}
			if (!smbusDeviceHandle.TryPromote(AorusDramColourPolicy.Instance))
			{
				return Incomplete(TxResult.Held);
			}
			string text = "aorus-dram ram:a67 addr=0x67 ed=3282 eb=0800 identity=repeated sticks=" + facts.Smbios.Memory.Count + " leds=6 protocol=pulse_emulation stream_cap=" + 4 + " save_command=none";
			lock (_sync)
			{
				_reported = true;
			}
			RgbLog.Once("aorus-dram:bound", text);
			return new IRgbDevice[1]
			{
				new AorusDramDevice(smbusDeviceHandle, facts.Smbios.Memory.Count, text)
			};
		}
		finally
		{
			if (detectionScope.Cancelled)
			{
				lock (_sync)
				{
					SmbusDeviceHandle handle = _handle;
					if (handle != null && !handle.Promoted)
					{
						DeviceHealthState health = _handle.Health;
						if ((uint)(health - 3) <= 1u)
						{
							_failed = true;
						}
						bus.RemovePermit(103);
						_handle = null;
					}
				}
			}
		}
	}

	private IReadOnlyList<IRgbDevice> Incomplete(TxResult result)
	{
		if ((result != TxResult.Nack && result != TxResult.DeviceDisabled) || 1 == 0)
		{
			LastAbort = result.ToString().ToLowerInvariant();
		}
		return Array.Empty<IRgbDevice>();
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
