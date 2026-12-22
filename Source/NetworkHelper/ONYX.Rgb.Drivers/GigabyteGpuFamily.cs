using System;

namespace ONYX.Rgb.Drivers;

public sealed class GigabyteGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.GigabyteGpu;

	public bool Handles(GpuAllowRow row)
	{
		GigabyteGpuVariant v;
		return GigabyteGpuFrames.TryVariant(row, out v);
	}

	public static RgbDeviceCaps CapsFor(GpuAllowRow row)
	{
		if (!GigabyteGpuFrames.TryVariant(row, out var v))
		{
			return new RgbDeviceCaps(((object)row != null && row.Bus == GpuBusType.Amd) ? RgbClass.GpuAmd : RgbClass.GpuNv, RgbHwModes.None, 0, HwSpeed: false, HwBrightness: false, PreferHwForFree: false, ReadOnly: true);
		}
		if (v == GigabyteGpuVariant.Fusion2Elite)
		{
			return new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static, 2, HwSpeed: false, HwBrightness: true, PreferHwForFree: false, ReadOnly: false, 0, StreamKeepAlive: false, 0, PreferHwForStatic: true);
		}
		if (row.Bus == GpuBusType.Amd)
		{
			return new RgbDeviceCaps(RgbClass.GpuAmd, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true);
		}
		bool flag = v == GigabyteGpuVariant.Blackwell && GigabyteGpuFrames.LayoutFor(row.Layout).NoDirect;
		bool flag2 = !flag && v == GigabyteGpuVariant.Blackwell && row.Quad.ToString() == "10DE:2C05:1458:4181";
		return new RgbDeviceCaps(RgbClass.GpuNv, RgbHwModes.Static | RgbHwModes.Breath | RgbHwModes.Cycle | RgbHwModes.Rainbow, (!flag) ? (flag2 ? 6 : 2) : 0, HwSpeed: true, HwBrightness: true, PreferHwForFree: true, ReadOnly: false, 0, !flag && v == GigabyteGpuVariant.Blackwell);
	}

	public bool Identify(GpuIdentityChannel ch, GpuAllowRow row, RgbDriverContext ctx, out object? facts)
	{
		facts = null;
		if (ch == null || (object)row == null || ch.Row != row)
		{
			return false;
		}
		if (!GigabyteGpuFrames.TryVariant(row, out var v))
		{
			ch.MarkRejected("gigabyte: row not handled");
			return false;
		}
		byte[] array = ((v == GigabyteGpuVariant.Blackwell) ? GigabyteGpuFrames.BlackwellQuery() : GigabyteGpuFrames.FusionQuery(row.WriteLen));
		byte[] array2 = new byte[4];
		TxResult txResult = ch.ExecutePair(GpuOp.RawWrite(array), GpuOp.RawRead(4), array2);
		if (txResult != TxResult.Ok)
		{
			ch.MarkRejected("gigabyte identity " + txResult);
			return false;
		}
		bool flag = ((v == GigabyteGpuVariant.Blackwell) ? GigabyteGpuFrames.BlackwellReplyOk(array2) : GigabyteGpuFrames.FusionReplyOk(array2));
		string text = GigabyteGpuDevice.Hex(array2);
		if (!flag)
		{
			ch.MarkRejected("gigabyte identity reply " + text);
			return false;
		}
		facts = new GigabyteGpuFacts(v, text, CapsFor(row));
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		if (ctx == null)
		{
			throw new ArgumentNullException("ctx");
		}
		if (!GigabyteGpuFrames.TryVariant(row, out var v) || target.Row != row)
		{
			throw new InvalidOperationException("ProgrammingError: gigabyte bind with a row this family does not handle");
		}
		if (!(facts is GigabyteGpuFacts gigabyteGpuFacts) || gigabyteGpuFacts.Variant != v)
		{
			throw new InvalidOperationException("ProgrammingError: gigabyte bind without its own identity facts");
		}
		return new GigabyteGpuDevice(target, row, v, gigabyteGpuFacts.ReplyHex, gigabyteGpuFacts.Caps, ctx);
	}
}
