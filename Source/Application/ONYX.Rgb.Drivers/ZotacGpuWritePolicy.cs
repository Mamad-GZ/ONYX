using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb.Drivers;

public sealed class ZotacGpuWritePolicy : GpuRegisterPolicy
{
	private readonly string _variant;

	public ZotacGpuWritePolicy(string variant)
	{
		_variant = variant;
	}

	public override bool Allows(in GpuOp op)
	{
		ReadOnlySpan<byte> span = op.Data.Span;
		string variant = _variant;
		if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EF()))
		{
			bool flag;
			if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EE()))
			{
				if (!(variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Eb()))
				{
					if (variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Ee())
					{
						if (op.Kind == GpuOpKind.ReadByteData)
						{
							return op.Reg == 16;
						}
						if (op.Kind == GpuOpKind.ReadI2cBlock)
						{
							if (op.Reg == 240)
							{
								return op.ReadLen == 32;
							}
							return false;
						}
						if (op.Kind != GpuOpKind.WriteByteData || span.Length != 1)
						{
							return false;
						}
						byte b = span[0];
						switch (op.Reg)
						{
						case 23:
							return b == 1;
						case 32:
							return b == 0;
						case 33:
							return b <= 2;
						case 34:
							return (uint)(b - 1) <= 2u;
						case 35:
						case 36:
						case 37:
						case 38:
						case 39:
						case 40:
							return true;
						case 41:
						case 42:
							return b <= 100;
						case 43:
							return b <= 1;
						case 44:
						case 45:
						case 46:
						case 47:
							return b == 0;
						default:
							return false;
						}
					}
					return false;
				}
				if (op.Kind == GpuOpKind.RawRead)
				{
					return op.ReadLen == 32;
				}
				if (op.Kind != GpuOpKind.RawWrite || span.Length < 1 || span[0] != 160)
				{
					return false;
				}
				if (span.Length == 8)
				{
					if (span[1] != 241 || !Zero(span, 2))
					{
						if (span[1] == 240 && span[2] == 0 && span[3] == 0 && span[4] == 0 && span[5] == 0 && span[6] <= 7)
						{
							return span[7] == 0;
						}
						return false;
					}
					return true;
				}
				flag = span.Length == 21 && span[1] == 1 && span[2] == 0 && span[3] == 0 && span[4] == 0 && span[5] <= 1 && span[6] <= 7;
				if (flag)
				{
					flag = (uint)span[7] <= 2u;
				}
				if (flag && span[11] <= 100 && span[12] <= 100 && span[13] == 0 && span[14] == 0 && span[15] <= 1)
				{
					return Zero(span, 16);
				}
				return false;
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				return op.ReadLen == 32;
			}
			if (op.Kind != GpuOpKind.RawWrite || span.Length != 8 || span[0] != 160)
			{
				return false;
			}
			if (span[1] == 241)
			{
				if (span[2] == 1)
				{
					return Zero(span, 3);
				}
				return false;
			}
			flag = span[1] == 0;
			if (flag)
			{
				byte b2 = span[2];
				flag = ((b2 == 0 || (uint)(b2 - 3) <= 1u) ? true : false);
			}
			if (flag && span[6] == 0)
			{
				return span[7] <= 9;
			}
			return false;
		}
		if (op.Kind == GpuOpKind.ReadI2cBlock)
		{
			if (op.Reg == 90)
			{
				return op.ReadLen == 32;
			}
			return false;
		}
		if (op.Kind == GpuOpKind.WriteI2cBlock && op.Reg == 90 && span.Length == 10 && span[0] == 0 && span[1] == 1 && span[2] <= 2 && span[6] <= 254 && (span[2] != 0 || span[6] == 45) && span[7] == 10 && span[8] == 8)
		{
			return span[9] == 0;
		}
		return false;
	}

	private static bool Zero(ReadOnlySpan<byte> d, int from)
	{
		for (int i = from; i < d.Length; i++)
		{
			if (d[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
