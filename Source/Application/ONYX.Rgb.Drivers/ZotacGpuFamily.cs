using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			bool flag2 = (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE() || ((variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()) ? true : false)) && row.Addr7 == 73 && row.Layout.Length == 0;
			if (!flag2)
			{
				bool flag3 = row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee() && row.Addr7 == 75;
				if (flag3)
				{
					string layout = row.Layout;
					flag3 = ((layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWN() || layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWn()) ? true : false);
				}
				flag2 = flag3;
			}
			flag = flag2 || (row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF() && row.Addr7 == 74 && row.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX() && row.Quad == new GpuQuad(4318, 12036, 6618, 5988));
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
			if (Rejected.TryGetValue(key2, out var value))
			{
				ch.MarkRejected(value.Reason);
				facts = value;
				return false;
			}
		}
		Span<byte> span = stackalloc byte[32];
		string variant = row.Variant;
		TxResult txResult;
		if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()))
		{
			if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()))
			{
				if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()))
				{
					if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee()))
					{
						return false;
					}
					Span<byte> readInto = stackalloc byte[1];
					GpuOp op = GpuOp.ReadByteData(16);
					txResult = ch.Execute(in op, readInto);
					if (txResult == TxResult.Ok)
					{
						op = GpuOp.ReadI2cBlock(240, 32);
						string version = ((ch.Execute(in op, span) == TxResult.Ok) ? ZotacGpuSeq.Ascii(span) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
						facts = new ZotacGpuFacts(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee(), key, version, (row.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWn()) ? 3 : 2, external: false, null);
						return true;
					}
				}
				else
				{
					GpuOp op = ZotacGpuSeq.RawRead();
					txResult = ch.Execute(in op, span);
					if (txResult == TxResult.Ok)
					{
						op = ZotacGpuSeq.V2VersionQuery();
						txResult = ch.Execute(in op);
						if (txResult == TxResult.Ok)
						{
							span.Clear();
							op = ZotacGpuSeq.RawRead();
							txResult = ch.Execute(in op, span);
							if (txResult == TxResult.Ok)
							{
								string text = ZotacGpuSeq.Ascii(span);
								if (!ZotacGpuSeq.V2Versions.TryGetValue(text, out (int, bool) value2))
								{
									return Reject(ch, key2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FWy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHr() + text + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHq() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gus() + Via(key) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHS(), out facts);
								}
								int num = ZotacGpuSeq.V2SyncZone(value2.Item1, value2.Item2);
								ZotacLook? seed = null;
								op = ZotacGpuSeq.V2StateQuery(num);
								if (ch.Execute(in op) == TxResult.Ok)
								{
									span.Clear();
									op = ZotacGpuSeq.RawRead();
									if (ch.Execute(in op, span) == TxResult.Ok)
									{
										seed = ZotacGpuSeq.ParseV2State(span, num);
									}
								}
								facts = new ZotacGpuFacts(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb(), key, text, value2.Item1, value2.Item2, seed);
								return true;
							}
						}
					}
				}
			}
			else
			{
				GpuOp op = ZotacGpuSeq.RawRead();
				txResult = ch.Execute(in op, span);
				if (txResult == TxResult.Ok)
				{
					facts = new ZotacGpuFacts(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE(), key, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX(), 1, external: false, null);
					return true;
				}
			}
		}
		else
		{
			GpuOp op = GpuOp.ReadI2cBlock(90, 32);
			txResult = ch.Execute(in op, span);
			if (txResult == TxResult.Ok)
			{
				string text2 = ZotacGpuSeq.Ascii(span.Slice(0, 10));
				if (text2 != _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwe())
				{
					return Reject(ch, key2, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fwp(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHQ() + text2 + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHq() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHR(), out facts);
				}
				facts = new ZotacGpuFacts(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF(), key, text2, 1, external: false, ZotacGpuSeq.State4A(span));
				return true;
			}
		}
		if ((uint)(txResult - 9) <= 1u)
		{
			return false;
		}
		bool flag = txResult == TxResult.BusError;
		return Reject(ch, key2, flag ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHT() + row.Variant + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHt()) : _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHs(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHU() + (flag ? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHV() : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHu() + txResult.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.lh())) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.DRw() + row.Quad.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Gus() + Via(key) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.FXB() + row.Addr7.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHv(), out facts);
	}

	private static bool Reject(GpuIdentityChannel ch, string key, string reason, string line, out object? facts)
	{
		ZotacGpuRejection zotacGpuRejection = new ZotacGpuRejection(reason, line);
		lock (SessionGate)
		{
			Rejected[key] = zotacGpuRejection;
		}
		ch.MarkRejected(reason);
		RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHW() + key, line);
		facts = zotacGpuRejection;
		return false;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null || !(facts is ZotacGpuFacts zotacGpuFacts) || !Handles(row) || target.Row != row || zotacGpuFacts.Variant != row.Variant)
		{
			throw new InvalidOperationException(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHw());
		}
		if (!(target.Endpoint.Policy is ZotacGpuWritePolicy))
		{
			RgbLog.Once(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHX() + target.DeviceId, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Fxs() + target.DeviceId + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHx());
		}
		return new ZotacGpuDevice(target, row, zotacGpuFacts, ctx);
	}

	internal static RgbDeviceCaps CapsFor(string variant)
	{
		bool flag = ((variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE() || variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()) ? true : false);
		return new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle, 0, HwSpeed: true, !flag, PreferHwForFree: true, ReadOnly: false, 3000);
	}

	internal static string Via(GpuBusKey bus)
	{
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
			Rejected.Clear();
		}
	}
}
