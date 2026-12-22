using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Drivers;

public sealed class SapphireGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public const byte Address = 40;

	internal static readonly RgbDeviceCaps Caps = new RgbDeviceCaps(RgbClass.GpuAmd, RgbHwModes.Static | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: false, PreferHwForFree: true);

	private static readonly object SessionGate = new object();

	private static readonly Dictionary<string, SapphireGpuRejection> Failed = new Dictionary<string, SapphireGpuRejection>(StringComparer.Ordinal);

	public RgbFamily Family => RgbFamily.SapphireGpu;

	public bool Handles(GpuAllowRow row)
	{
		if ((object)row != null && row.Family == RgbFamily.SapphireGpu && row.Variant == "v3" && row.Bus == GpuBusType.Amd && row.Addr7 == 40)
		{
			return row.Quad.Ven == 4098;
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
		string key2 = SessionKey(row, key);
		lock (SessionGate)
		{
			if (Failed.TryGetValue(key2, out SapphireGpuRejection value))
			{
				ch.MarkRejected(value.Reason);
				facts = value;
				return false;
			}
		}
		byte[] array = new byte[SapphireV3Seq.StateRegs.Length];
		Span<byte> readInto = stackalloc byte[1];
		for (int i = 0; i < SapphireV3Seq.StateRegs.Length; array[i] = readInto[0], i++)
		{
			TxResult txResult = ch.Execute(GpuOp.ReadByteData(SapphireV3Seq.StateRegs[i]), readInto);
			bool flag;
			switch (txResult)
			{
			case TxResult.Ok:
				continue;
			case TxResult.RateLimited:
			case TxResult.Held:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag)
			{
				return false;
			}
			string what = ((i == 0) ? "presence read" : ("state read 0x" + SapphireV3Seq.StateRegs[i].ToString("X2"))) + ((txResult == TxResult.BusError) ? " failed (transport error)" : (" refused (" + txResult.ToString() + ")"));
			string reason;
			if (txResult != TxResult.BusError)
			{
				reason = "sapphire_v3_identity_refused";
			}
			else
			{
				reason = ((i == 0) ? "sapphire_v3_presence_read_failed" : "sapphire_v3_state_read_failed");
			}
			facts = Reject(ch, row, key, key2, reason, what);
			return false;
		}
		SapphireV3Snapshot sapphireV3Snapshot = new SapphireV3Snapshot(array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9]);
		if (sapphireV3Snapshot.External > 1 || sapphireV3Snapshot.Mode > 7)
		{
			facts = Reject(ch, row, key, key2, "sapphire_v3_implausible", "implausible state 0F=" + sapphireV3Snapshot.External.ToString("X2") + " 10=" + sapphireV3Snapshot.Mode.ToString("X2"));
			return false;
		}
		facts = new SapphireGpuFacts(key, sapphireV3Snapshot);
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null || !(facts is SapphireGpuFacts f) || !Handles(row) || target.Row != row)
		{
			throw new InvalidOperationException("ProgrammingError: Sapphire GPU Bind without matching identity facts");
		}
		if (!(target.Endpoint.Policy is SapphireV3WritePolicy))
		{
			RgbLog.Once("sapphire-gpu:no-policy:" + target.DeviceId, "sapphire-gpu " + target.DeviceId + ": target bound without the V3 write-set; driver-side check still applies");
		}
		return new SapphireGpuDevice(target, row, f, ctx.Clock);
	}

	internal static string Via(GpuBusKey bus)
	{
		return "adl adapter " + bus.Index + " bus " + bus.BusNumber + " line 1";
	}

	private static SapphireGpuRejection Reject(GpuIdentityChannel ch, GpuAllowRow row, GpuBusKey bus, string key, string reason, string what)
	{
		string text = "[RGB][sapphire-gpu] " + what + " on " + row.Quad.ToString() + " via " + Via(bus) + " addr 0x28; device disabled for this session";
		SapphireGpuRejection sapphireGpuRejection = new SapphireGpuRejection(reason, text);
		lock (SessionGate)
		{
			Failed[key] = sapphireGpuRejection;
		}
		ch.MarkRejected(reason);
		RgbLog.Once("sapphire-gpu:reject:" + key, text);
		return sapphireGpuRejection;
	}

	internal static void AllowRecovery(GpuAllowRow row, GpuBusKey bus)
	{
		lock (SessionGate)
		{
			string key = SessionKey(row, bus);
			bool flag = Failed.TryGetValue(key, out SapphireGpuRejection value);
			if (flag)
			{
				string reason = value.Reason;
				bool flag2 = ((reason == "sapphire_v3_presence_read_failed" || reason == "sapphire_v3_state_read_failed") ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				Failed.Remove(key);
			}
		}
	}

	private static string SessionKey(GpuAllowRow row, GpuBusKey bus)
	{
		return row.Quad.ToString() + "|" + bus.Type.ToString() + "|bus" + bus.BusNumber + "|" + row.Addr7.ToString("X2");
	}

	internal static void ResetSessionForTest()
	{
		lock (SessionGate)
		{
			Failed.Clear();
		}
	}
}
