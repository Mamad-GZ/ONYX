using System;

namespace ONYX.Rgb.Drivers;

internal sealed class AsusAuraGpuPolicy : GpuRegisterPolicy
{
	public const byte RegRed = 4;

	public const byte RegGreen = 5;

	public const byte RegBlue = 6;

	public const byte RegMode = 7;

	public const byte RegMagicHi = 32;

	public const byte RegMagicLo = 33;

	public const byte ModeStatic = 1;

	public const byte ModeBreath = 2;

	public const byte ModeCycle = 4;

	public override bool Allows(in GpuOp op)
	{
		switch (op.Kind)
		{
		case GpuOpKind.ReadByteData:
		{
			byte reg = op.Reg;
			if ((uint)(reg - 4) <= 3u || (uint)(reg - 32) <= 1u)
			{
				return true;
			}
			return false;
		}
		case GpuOpKind.WriteByteData:
		{
			ReadOnlyMemory<byte> data = op.Data;
			if (data.Length != 1)
			{
				return false;
			}
			byte reg = op.Reg;
			if ((uint)(reg - 4) <= 2u)
			{
				return true;
			}
			bool flag = op.Reg == 7;
			if (flag)
			{
				data = op.Data;
				reg = data.Span[0];
				bool flag2 = (((uint)(reg - 1) <= 1u || reg == 4) ? true : false);
				flag = flag2;
			}
			return flag;
		}
		default:
			return false;
		}
	}
}
