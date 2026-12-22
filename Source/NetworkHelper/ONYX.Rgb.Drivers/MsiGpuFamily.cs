using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Drivers;

public sealed class MsiGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public const byte Address = 104;

	private static readonly ushort[] DeniedSubsys = new ushort[5] { 49920, 13154, 13826, 13827, 13161 };

	private static readonly object SessionGate = new object();

	private static readonly Dictionary<string, MsiGpuRejection> Nacked = new Dictionary<string, MsiGpuRejection>(StringComparer.Ordinal);

	public RgbFamily Family => RgbFamily.MsiGpu;

	internal static bool UsesV1StartFlag(GpuAllowRow row)
	{
		if (row.Bus == GpuBusType.Nv && row.Family == RgbFamily.MsiGpu && row.Variant == "v1" && row.Addr7 == 104)
		{
			return !(row.Quad == new GpuQuad(4318, 8710, 5218, 14487));
		}
		return true;
	}

	public bool Handles(GpuAllowRow row)
	{
		if ((object)row != null && row.Family == RgbFamily.MsiGpu && ((row.Bus == GpuBusType.Nv && row.Quad.Ven == 4318) || (row.Bus == GpuBusType.Amd && row.Quad.Ven == 4098 && row.Variant == "v1")) && row.Addr7 == 104 && row.Quad.SubVen == 5218 && (row.Variant == "v1" || row.Variant == "v2"))
		{
			return Array.IndexOf(DeniedSubsys, row.Quad.SubDev) < 0;
		}
		return false;
	}

	public bool Identify(GpuIdentityChannel ch, GpuAllowRow row, RgbDriverContext ctx, out object? facts)
	{
		facts = null;
		if (ch == null || !Handles(row) || ch.Row != row)
		{
			return false;
		}
		GpuBusKey key = ch.Owner.Bus.Key;
		bool flag = row.Variant == "v2";
		string text = SessionKey(row, key);
		lock (SessionGate)
		{
			if (Nacked.TryGetValue(text, out MsiGpuRejection value))
			{
				ch.MarkRejected(value.Reason);
				facts = value;
				return false;
			}
		}
		Span<byte> readInto = stackalloc byte[1];
		TxResult txResult = ch.Execute(GpuOp.ReadByteData(34), readInto);
		bool flag2;
		switch (txResult)
		{
		case TxResult.Ok:
			facts = new MsiGpuFacts(flag, key, readInto[0], UsesV1StartFlag(row));
			return true;
		case TxResult.RateLimited:
		case TxResult.Held:
			flag2 = true;
			break;
		default:
			flag2 = false;
			break;
		}
		if (flag2)
		{
			return false;
		}
		string reason;
		string text3;
		if (txResult == TxResult.BusError)
		{
			string text2 = (flag ? "v2" : "v1");
			reason = (flag ? "msi_gpu_v2_read_nack" : "msi_gpu_v1_read_nack");
			text3 = "[RGB][msi-gpu] presence read failed (" + text2 + " read NACK) on " + row.Quad.ToString() + " via " + Via(key) + " addr 0x68; device disabled for this session";
		}
		else
		{
			reason = "msi_gpu_identity_refused";
			text3 = "[RGB][msi-gpu] presence read refused (" + txResult.ToString() + ") on " + row.Quad.ToString() + " via " + Via(key) + " addr 0x68; device disabled for this session";
		}
		MsiGpuRejection msiGpuRejection = new MsiGpuRejection(reason, text3);
		lock (SessionGate)
		{
			Nacked[text] = msiGpuRejection;
		}
		ch.MarkRejected(reason);
		RgbLog.Once("msi-gpu:reject:" + text, text3);
		facts = msiGpuRejection;
		return false;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null || !(facts is MsiGpuFacts f) || !Handles(row) || target.Row != row)
		{
			throw new InvalidOperationException("ProgrammingError: MSI GPU Bind without matching identity facts");
		}
		if (!(target.Endpoint.Policy is MsiGpuWritePolicy))
		{
			RgbLog.Once("msi-gpu:no-policy:" + target.DeviceId, "msi-gpu " + target.DeviceId + ": target bound without the MSI write-set; driver-side check still applies");
		}
		return new MsiGpuDevice(target, row, f, ctx);
	}

	internal static RgbDeviceCaps CapsFor(bool v2)
	{
		return new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, (!v2) ? 2 : 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);
	}

	internal static string Via(GpuBusKey bus)
	{
		if (bus.Type != GpuBusType.Nv)
		{
			return "adl adapter " + bus.Index + " line 1";
		}
		return "nvapi handle " + bus.Index + " port 1";
	}

	private static string SessionKey(GpuAllowRow row, GpuBusKey bus)
	{
		return row.Quad.ToString() + "|" + bus.Type.ToString() + "|" + bus.Index + "|" + bus.BusNumber + "|" + row.Addr7.ToString("X2");
	}

	internal static void ResetSessionForTest()
	{
		lock (SessionGate)
		{
			Nacked.Clear();
		}
	}
}
