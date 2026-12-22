using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
		if (row.Bus == GpuBusType.Nv && row.Family == RgbFamily.MsiGpu && row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB() && row.Addr7 == 104)
		{
			return !(row.Quad == new GpuQuad(4318, 8710, 5218, 14487));
		}
		return true;
	}

	public bool Handles(GpuAllowRow row)
	{
		if ((object)row != null && row.Family == RgbFamily.MsiGpu && ((row.Bus == GpuBusType.Nv && row.Quad.Ven == 4318) || (row.Bus == GpuBusType.Amd && row.Quad.Ven == 4098 && row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB())) && row.Addr7 == 104 && row.Quad.SubVen == 5218 && (row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB() || row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()))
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
		bool flag = row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb();
		string text = SessionKey(row, key);
		lock (SessionGate)
		{
			if (Nacked.TryGetValue(text, out var value))
			{
				ch.MarkRejected(value.Reason);
				facts = value;
				return false;
			}
		}
		Span<byte> readInto = stackalloc byte[1];
		GpuOp op = GpuOp.ReadByteData(34);
		TxResult txResult = ch.Execute(in op, readInto);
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
			string text2 = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EB());
			reason = (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FpG() : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fox());
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPt() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FPU() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gus() + Via(key) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHe();
		}
		else
		{
			reason = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHF();
			text3 = _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHf() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.GLg() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gus() + Via(key) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHe();
		}
		MsiGpuRejection msiGpuRejection = new MsiGpuRejection(reason, text3);
		lock (SessionGate)
		{
			Nacked[text] = msiGpuRejection;
		}
		ch.MarkRejected(reason);
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHG() + text, text3);
		facts = msiGpuRejection;
		return false;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null || !(facts is MsiGpuFacts f) || !Handles(row) || target.Row != row)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHg());
		}
		if (!(target.Endpoint.Policy is MsiGpuWritePolicy))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHH() + target.DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FRj() + target.DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHh());
		}
		return new MsiGpuDevice(target, row, f, ctx);
	}

	internal static RgbDeviceCaps CapsFor(bool v2)
	{
		return new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, (!v2) ? 2 : 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);
	}

	internal static string Via(GpuBusKey bus)
	{
		if (bus.Type != 0)
		{
			return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHI() + bus.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHi();
		}
		return _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHJ() + bus.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHj();
	}

	private static string SessionKey(GpuAllowRow row, GpuBusKey bus)
	{
		return row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + bus.Type.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + bus.Index + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + bus.BusNumber + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Kc() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt());
	}

	internal static void ResetSessionForTest()
	{
		lock (SessionGate)
		{
			Nacked.Clear();
		}
	}
}
