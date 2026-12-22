namespace ONYX.Rgb.Drivers;

public sealed class AsusEneGpuFamily : IGpuFamily, IRgbFamilyInfo
{
	public RgbFamily Family => RgbFamily.AsusEneGpu;

	public bool Handles(GpuAllowRow row)
	{
		if ((object)row != null && row.Family == RgbFamily.AsusEneGpu && row.Variant == "ene" && row.Addr7 == 103)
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
		TxResult txResult = ch.Execute(GpuOp.ReadByte(), array);
		if (txResult == TxResult.BusError && ch.State == DeviceHealthState.Unknown)
		{
			txResult = ch.Execute(GpuOp.ReadByteData(0), array);
		}
		if (txResult != TxResult.Ok)
		{
			ch.MarkRejected("ene presence " + txResult);
			return false;
		}
		for (int i = 0; i < 16; i++)
		{
			txResult = ch.Execute(GpuOp.ReadByteData((byte)(160 + i)), array);
			if (txResult != TxResult.Ok || array[0] != i)
			{
				ch.MarkRejected("ene signature 0x" + (160 + i).ToString("X2") + ((txResult == TxResult.Ok) ? ("=" + array[0].ToString("X2")) : (" " + txResult)));
				return false;
			}
		}
		RgbDeviceCaps caps = AsusEneGpuDevice.CapsFor(row, 0);
		facts = new AsusGpuBindFacts(caps, new AsusEneGpuPolicy(), "ramp 00..0F");
		return true;
	}

	public IRgbDevice Bind(GpuI2cTarget target, GpuAllowRow row, object? facts, RgbDriverContext ctx)
	{
		AsusEneGpuPolicy asusEneGpuPolicy = (facts as AsusGpuBindFacts)?.Policy as AsusEneGpuPolicy;
		AsusEneGpuDevice asusEneGpuDevice = new AsusEneGpuDevice(target, row, asusEneGpuPolicy ?? new AsusEneGpuPolicy(), ctx);
		if (asusEneGpuPolicy == null || !AsusGpu.BoundWithPolicy(target, asusEneGpuPolicy) || target.Row != row)
		{
			AsusGpu.FailClosed(target, TxResult.ProgrammingError, "ene gpu bound without its register policy");
			return asusEneGpuDevice;
		}
		asusEneGpuDevice.RunStageB();
		return asusEneGpuDevice;
	}
}
