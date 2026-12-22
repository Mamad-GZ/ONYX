namespace ONYX.Rgb.Drivers;

public sealed class AsusAuraGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.AsusAuraGpu;

	public bool Handles(GpuAllowRow row)
	{
		bool flag = (object)row != null && row.Family == RgbFamily.AsusAuraGpu && row.Variant == "aura_legacy";
		if (flag)
		{
			byte addr = row.Addr7;
			bool flag2 = (uint)(addr - 41) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return GpuShapeTable.For(row.Family, row.Variant).Known;
		}
		return false;
	}

	public bool Identify(GpuIdentityChannel ch, GpuAllowRow row, RgbDriverContext ctx, out object? facts)
	{
		facts = null;
		if (ch == null || (object)row == null || !Handles(row) || ch.Row != row)
		{
			return false;
		}
		byte[] array = new byte[1];
		TxResult txResult = ch.Execute(GpuOp.ReadByteData(32), array);
		if (txResult != TxResult.Ok)
		{
			ch.MarkRejected("aura magic 0x20 read " + txResult);
			return false;
		}
		byte b = array[0];
		if (b != 21)
		{
			ch.MarkRejected("aura magic 0x20=" + b.ToString("X2"));
			return false;
		}
		txResult = ch.Execute(GpuOp.ReadByteData(33), array);
		if (txResult != TxResult.Ok)
		{
			ch.MarkRejected("aura magic 0x21 read " + txResult);
			return false;
		}
		if (array[0] != 137)
		{
			ch.MarkRejected("aura magic 0x21=" + array[0].ToString("X2"));
			return false;
		}
		facts = new AsusGpuBindFacts(AsusAuraGpuDevice.CapsFor(row), new AsusAuraGpuPolicy(), "15 89");
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		AsusGpuBindFacts asusGpuBindFacts = facts as AsusGpuBindFacts;
		AsusAuraGpuDevice result = new AsusAuraGpuDevice(target, row, asusGpuBindFacts?.Identity ?? "");
		if (asusGpuBindFacts == null || !(asusGpuBindFacts.Policy is AsusAuraGpuPolicy) || !AsusGpu.BoundWithPolicy(target, asusGpuBindFacts.Policy) || target.Row != row)
		{
			AsusGpu.FailClosed(target, TxResult.ProgrammingError, "aura gpu bound without its register policy");
		}
		return result;
	}
}
