using System;

namespace ONYX.Rgb.Drivers;

public sealed class MsiGpuWritePolicy : GpuRegisterPolicy
{
	private readonly bool _v2;

	private readonly bool _v1StartFlag;

	public MsiGpuWritePolicy(bool v2, bool v1StartFlag = true)
	{
		_v2 = v2;
		_v1StartFlag = v1StartFlag;
	}

	public override bool Allows(in GpuOp op)
	{
		ReadOnlySpan<byte> span = op.Data.Span;
		switch (op.Kind)
		{
		case GpuOpKind.ReadByteData:
			if (!_v2)
			{
				if (op.Reg != 34)
				{
					byte reg2 = op.Reg;
					if (reg2 < 39 || reg2 > 44)
					{
						reg2 = op.Reg;
						if ((reg2 < 48 || reg2 > 50) && op.Reg != 54)
						{
							return op.Reg == 56;
						}
					}
				}
				return true;
			}
			return false;
		case GpuOpKind.WriteByteData:
		{
			if (span.Length != 1)
			{
				return false;
			}
			byte b = span[0];
			switch (op.Reg)
			{
			case 34:
				return MsiGpuSeq.IsSentMode(b, _v2);
			case 48:
			case 49:
			case 50:
				return true;
			case 54:
				return MsiGpuSeq.IsBrightReg(b, _v2);
			case 56:
				if ((uint)(b - 1) <= 1u || b == 4)
				{
					return true;
				}
				return false;
			case 38:
				if (!_v2 && _v1StartFlag)
				{
					return b == 0;
				}
				return false;
			case 46:
				if (_v2)
				{
					return b == 0;
				}
				return false;
			case 70:
				if (_v2)
				{
					return b <= 3;
				}
				return false;
			default:
				return false;
			}
		}
		case GpuOpKind.WriteI2cBlock:
			if (_v2)
			{
				byte reg = op.Reg;
				if (reg >= 39 && reg <= 41)
				{
					return span.Length == 3;
				}
			}
			return false;
		default:
			return false;
		}
	}
}
