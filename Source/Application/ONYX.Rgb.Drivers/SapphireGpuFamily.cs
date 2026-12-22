using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		if ((object)row != null && row.Family == RgbFamily.SapphireGpu && row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ed() && row.Bus == GpuBusType.Amd && row.Addr7 == 40)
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
			if (Failed.TryGetValue(key2, out var value))
			{
				ch.MarkRejected(value.Reason);
				facts = value;
				return false;
			}
		}
		byte[] array = new byte[SapphireV3Seq.StateRegs.Length];
		Span<byte> readInto = stackalloc byte[1];
		for (int i = 0; i < SapphireV3Seq.StateRegs.Length; i++)
		{
			GpuOp op = GpuOp.ReadByteData(SapphireV3Seq.StateRegs[i]);
			TxResult txResult = ch.Execute(in op, readInto);
			if (txResult != 0)
			{
				if ((uint)(txResult - 9) <= 1u)
				{
					return false;
				}
				string what = ((i == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHk() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHK() + SapphireV3Seq.StateRegs[i].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()))) + ((txResult == TxResult.BusError) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHl() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHL() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh()));
				string reason = ((txResult == TxResult.BusError) ? ((i == 0) ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWt() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWU()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHM());
				facts = Reject(ch, row, key, key2, reason, what);
				return false;
			}
			array[i] = readInto[0];
		}
		SapphireV3Snapshot sapphireV3Snapshot = new SapphireV3Snapshot(array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9]);
		if (sapphireV3Snapshot.External > 1 || sapphireV3Snapshot.Mode > 7)
		{
			facts = Reject(ch, row, key, key2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FTl(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHm() + sapphireV3Snapshot.External.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FxD() + sapphireV3Snapshot.Mode.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			return false;
		}
		facts = new SapphireGpuFacts(key, sapphireV3Snapshot);
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null || !(facts is SapphireGpuFacts f) || !Handles(row) || target.Row != row)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHN());
		}
		if (!(target.Endpoint.Policy is SapphireV3WritePolicy))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHn() + target.DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FUl() + target.DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHO());
		}
		return new SapphireGpuDevice(target, row, f, ctx.Clock);
	}

	internal static string Via(GpuBusKey bus)
	{
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHI() + bus.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWs() + bus.BusNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHi();
	}

	private static SapphireGpuRejection Reject(GpuIdentityChannel ch, GpuAllowRow row, GpuBusKey bus, string key, string reason, string what)
	{
		string text = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FsW() + what + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRw() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gus() + Via(bus) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHo();
		SapphireGpuRejection sapphireGpuRejection = new SapphireGpuRejection(reason, text);
		lock (SessionGate)
		{
			Failed[key] = sapphireGpuRejection;
		}
		ch.MarkRejected(reason);
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHP() + key, text);
		return sapphireGpuRejection;
	}

	internal static void AllowRecovery(GpuAllowRow row, GpuBusKey bus)
	{
		lock (SessionGate)
		{
			string key = SessionKey(row, bus);
			SapphireGpuRejection value;
			bool flag = Failed.TryGetValue(key, out value);
			if (flag)
			{
				string reason = value.Reason;
				flag = ((reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWt() || reason == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EWU()) ? true : false);
			}
			if (flag)
			{
				Failed.Remove(key);
			}
		}
	}

	private static string SessionKey(GpuAllowRow row, GpuBusKey bus)
	{
		return row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + bus.Type.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHp() + bus.BusNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
	}

	internal static void ResetSessionForTest()
	{
		lock (SessionGate)
		{
			Failed.Clear();
		}
	}
}
