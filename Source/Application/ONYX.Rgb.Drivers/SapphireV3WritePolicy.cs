using System;

namespace ONYX.Rgb.Drivers;

public sealed class SapphireV3WritePolicy : GpuRegisterPolicy
{
	public static readonly SapphireV3WritePolicy Instance = new SapphireV3WritePolicy();

	public override bool Allows(in GpuOp op)
	{
		if (op.Kind == GpuOpKind.ReadByteData)
		{
			return Array.IndexOf(SapphireV3Seq.StateRegs, op.Reg) >= 0;
		}
		if (op.Kind == GpuOpKind.WriteByteData)
		{
			ReadOnlyMemory<byte> data = op.Data;
			if (data.Length == 1)
			{
				byte reg = op.Reg;
				data = op.Data;
				return SapphireV3Seq.WriteAllowed(reg, data.Span[0]);
			}
		}
		return false;
	}
}
