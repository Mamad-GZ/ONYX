using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class AsusAuraGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.AsusAuraGpu;

	public bool Handles(GpuAllowRow row)
	{
		bool flag = (object)row != null && row.Family == RgbFamily.AsusAuraGpu && row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EA();
		if (flag)
		{
			flag = (uint)(row.Addr7 - 41) <= 1u;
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
		GpuOp op = GpuOp.ReadByteData(32);
		TxResult txResult = ch.Execute(in op, array);
		if (txResult != 0)
		{
			ch.MarkRejected(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggW() + txResult);
			return false;
		}
		byte b = array[0];
		if (b != 21)
		{
			ch.MarkRejected(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggw() + b.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			return false;
		}
		op = GpuOp.ReadByteData(33);
		txResult = ch.Execute(in op, array);
		if (txResult != 0)
		{
			ch.MarkRejected(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggX() + txResult);
			return false;
		}
		if (array[0] != 137)
		{
			ch.MarkRejected(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggx() + array[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()));
			return false;
		}
		facts = new AsusGpuBindFacts(AsusAuraGpuDevice.CapsFor(row), new AsusAuraGpuPolicy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ewi());
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		AsusGpuBindFacts asusGpuBindFacts = facts as AsusGpuBindFacts;
		AsusAuraGpuDevice result = new AsusAuraGpuDevice(target, row, asusGpuBindFacts?.Identity ?? _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.bX());
		if (asusGpuBindFacts == null || !(asusGpuBindFacts.Policy is AsusAuraGpuPolicy) || !AsusGpu.BoundWithPolicy(target, asusGpuBindFacts.Policy) || target.Row != row)
		{
			AsusGpu.FailClosed(target, TxResult.ProgrammingError, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggY());
		}
		return result;
	}
}
