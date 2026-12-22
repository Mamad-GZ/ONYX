using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class AsusEneGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.AsusEneGpu;

	public bool Handles(GpuAllowRow row)
	{
		if ((object)row != null && row.Family == RgbFamily.AsusEneGpu && row.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ea() && row.Addr7 == 103)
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
		GpuOp op = GpuOp.ReadByte();
		TxResult txResult = ch.Execute(in op, array);
		if (txResult == TxResult.BusError && ch.State == DeviceHealthState.Unknown)
		{
			op = GpuOp.ReadByteData(0);
			txResult = ch.Execute(in op, array);
		}
		if (txResult != 0)
		{
			ch.MarkRejected(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggy() + txResult);
			return false;
		}
		for (int i = 0; i < 16; i++)
		{
			op = GpuOp.ReadByteData((byte)(160 + i));
			txResult = ch.Execute(in op, array);
			if (txResult != 0 || array[0] != i)
			{
				ch.MarkRejected(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggZ() + (160 + i).ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + ((txResult == TxResult.Ok) ? (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.cz() + array[0].ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt())) : (_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ET() + txResult)));
				return false;
			}
		}
		RgbDeviceCaps caps = AsusEneGpuDevice.CapsFor(row, 0);
		facts = new AsusGpuBindFacts(caps, new AsusEneGpuPolicy(), _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ggz());
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		AsusEneGpuPolicy asusEneGpuPolicy = (facts as AsusGpuBindFacts)?.Policy as AsusEneGpuPolicy;
		AsusEneGpuDevice asusEneGpuDevice = new AsusEneGpuDevice(target, row, asusEneGpuPolicy ?? new AsusEneGpuPolicy(), ctx);
		if (asusEneGpuPolicy == null || !AsusGpu.BoundWithPolicy(target, asusEneGpuPolicy) || target.Row != row)
		{
			AsusGpu.FailClosed(target, TxResult.ProgrammingError, _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.gHA());
			return asusEneGpuDevice;
		}
		asusEneGpuDevice.RunStageB();
		return asusEneGpuDevice;
	}
}
