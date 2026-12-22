using System;
using System.Collections.Generic;

namespace ONYX.Rgb.Drivers;

public sealed class ZotacGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public const ushort SubVen = 6618;

	private static readonly object SessionGate = new object();

	private static readonly Dictionary<string, ZotacGpuRejection> Rejected = new Dictionary<string, ZotacGpuRejection>(StringComparer.Ordinal);

	public RgbFamily Family => RgbFamily.ZotacGpu;

	public bool Handles(GpuAllowRow row)
	{
		bool flag = (object)row != null && row.Family == RgbFamily.ZotacGpu && row.Bus == GpuBusType.Nv && row.Quad.SubVen == 6618;
		if (flag)
		{
			string variant = row.Variant;
			bool flag2 = ((variant == "turing" || variant == "v2") ? true : false);
			bool flag3 = flag2 && row.Addr7 == 73 && row.Layout.Length == 0;
			if (!flag3)
			{
				bool flag4 = row.Variant == "rtx50" && row.Addr7 == 75;
				if (flag4)
				{
					string layout = row.Layout;
					bool flag5 = ((layout == "z2" || layout == "z3") ? true : false);
					flag4 = flag5;
				}
				flag3 = flag4;
			}
			flag = flag3 || (row.Variant == "4a" && row.Addr7 == 74 && row.Layout == "" && row.Quad == new GpuQuad(4318, 12036, 6618, 5988));
		}
		return flag;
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
			if (Rejected.TryGetValue(key2, out ZotacGpuRejection value))
			{
				ch.MarkRejected(value.Reason);
				facts = value;
				return false;
			}
		}
		Span<byte> span = stackalloc byte[32];
		TxResult txResult;
		switch (row.Variant)
		{
		case "4a":
			txResult = ch.Execute(GpuOp.ReadI2cBlock(90, 32), span);
			if (txResult == TxResult.Ok)
			{
				string text = ZotacGpuSeq.Ascii(span.Slice(0, 10));
				if (text != "N764E-1001")
				{
					return Reject(ch, key2, "zotac_4a_unknown_version", "[RGB][zotac-gpu] unknown 4a controller version '" + text + "' on " + row.Quad.ToString() + "; device not controlled", out facts);
				}
				facts = new ZotacGpuFacts("4a", key, text, 1, external: false, ZotacGpuSeq.State4A(span));
				return true;
			}
			break;
		case "turing":
			txResult = ch.Execute(ZotacGpuSeq.RawRead(), span);
			if (txResult == TxResult.Ok)
			{
				facts = new ZotacGpuFacts("turing", key, "", 1, external: false, null);
				return true;
			}
			break;
		case "v2":
		{
			txResult = ch.Execute(ZotacGpuSeq.RawRead(), span);
			if (txResult != TxResult.Ok)
			{
				break;
			}
			txResult = ch.Execute(ZotacGpuSeq.V2VersionQuery());
			if (txResult != TxResult.Ok)
			{
				break;
			}
			span.Clear();
			txResult = ch.Execute(ZotacGpuSeq.RawRead(), span);
			if (txResult != TxResult.Ok)
			{
				break;
			}
			string text2 = ZotacGpuSeq.Ascii(span);
			if (!ZotacGpuSeq.V2Versions.TryGetValue(text2, out (int, bool) value2))
			{
				return Reject(ch, key2, "zotac_v2_unknown_version", "[RGB][zotac-gpu] unknown v2 controller version '" + text2 + "' on " + row.Quad.ToString() + " via " + Via(key) + " addr 0x49; device not controlled", out facts);
			}
			int num = ZotacGpuSeq.V2SyncZone(value2.Item1, value2.Item2);
			ZotacLook? seed = null;
			if (ch.Execute(ZotacGpuSeq.V2StateQuery(num)) == TxResult.Ok)
			{
				span.Clear();
				if (ch.Execute(ZotacGpuSeq.RawRead(), span) == TxResult.Ok)
				{
					seed = ZotacGpuSeq.ParseV2State(span, num);
				}
			}
			facts = new ZotacGpuFacts("v2", key, text2, value2.Item1, value2.Item2, seed);
			return true;
		}
		case "rtx50":
		{
			Span<byte> readInto = stackalloc byte[1];
			txResult = ch.Execute(GpuOp.ReadByteData(16), readInto);
			if (txResult == TxResult.Ok)
			{
				string version = ((ch.Execute(GpuOp.ReadI2cBlock(240, 32), span) == TxResult.Ok) ? ZotacGpuSeq.Ascii(span) : "");
				facts = new ZotacGpuFacts("rtx50", key, version, (row.Layout == "z3") ? 3 : 2, external: false, null);
				return true;
			}
			break;
		}
		default:
			return false;
		}
		if ((uint)(txResult - 9) <= 1u)
		{
			return false;
		}
		bool flag = txResult == TxResult.BusError;
		return Reject(ch, key2, flag ? ("zotac_gpu_" + row.Variant + "_read_nack") : "zotac_gpu_identity_refused", "[RGB][zotac-gpu] presence " + (flag ? "read failed (NACK)" : ("refused (" + txResult.ToString() + ")")) + " on " + row.Quad.ToString() + " via " + Via(key) + " addr 0x" + row.Addr7.ToString("X2") + "; device disabled for this session", out facts);
	}

	private static bool Reject(GpuIdentityChannel ch, string key, string reason, string line, out object? facts)
	{
		ZotacGpuRejection zotacGpuRejection = new ZotacGpuRejection(reason, line);
		lock (SessionGate)
		{
			Rejected[key] = zotacGpuRejection;
		}
		ch.MarkRejected(reason);
		RgbLog.Once("zotac-gpu:reject:" + key, line);
		facts = zotacGpuRejection;
		return false;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null || !(facts is ZotacGpuFacts zotacGpuFacts) || !Handles(row) || target.Row != row || zotacGpuFacts.Variant != row.Variant)
		{
			throw new InvalidOperationException("ProgrammingError: ZOTAC GPU Bind without matching identity facts");
		}
		if (!(target.Endpoint.Policy is ZotacGpuWritePolicy))
		{
			RgbLog.Once("zotac-gpu:no-policy:" + target.DeviceId, "zotac-gpu " + target.DeviceId + ": target bound without the ZOTAC write-set; driver-side check still applies");
		}
		return new ZotacGpuDevice(target, row, zotacGpuFacts, ctx);
	}

	internal static RgbDeviceCaps CapsFor(string variant)
	{
		bool flag = ((variant == "turing" || variant == "4a") ? true : false);
		return new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle, 0, HwSpeed: true, !flag, PreferHwForFree: true, ReadOnly: false, 3000);
	}

	internal static string Via(GpuBusKey bus)
	{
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
			Rejected.Clear();
		}
	}
}
