using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public sealed class GpuFamilyShapes
{
	internal enum ShapeKind
	{
		None,
		AuraLegacy,
		Ene,
		MsiV1,
		MsiV2,
		Fusion1,
		Fusion2,
		Blackwell,
		SapphireV3,
		ZotacTuring,
		ZotacV2,
		ZotacRtx50,
		Zotac4A,
		Fusion2Elite
	}

	private static readonly byte[] SapphireIdentityRegs = new byte[10] { 0, 15, 16, 17, 19, 21, 22, 26, 27, 28 };

	public const int MaxRawWrite = 64;

	public const int MaxRegisterPayload = 32;

	public const int MaxRead = 32;

	public RgbFamily Family { get; }

	public string Variant { get; }

	internal ShapeKind Kind { get; }

	public bool Known => Kind != ShapeKind.None;

	public bool UsesEnePairs => Kind == ShapeKind.Ene;

	internal GpuFamilyShapes(RgbFamily family, string variant, ShapeKind kind)
	{
		Family = family;
		Variant = variant;
		Kind = kind;
	}

	public static bool WithinGlobalCeilings(in GpuOp op)
	{
		int length = op.Data.Length;
		switch (op.Kind)
		{
		case GpuOpKind.RawWrite:
			if (length >= 1)
			{
				return length <= 64;
			}
			return false;
		case GpuOpKind.WriteI2cBlock:
			if (length >= 1)
			{
				return length <= 32;
			}
			return false;
		case GpuOpKind.WriteSmbusBlock:
			if (length >= 1)
			{
				return length <= 32;
			}
			return false;
		case GpuOpKind.WriteByteData:
			return length == 1;
		case GpuOpKind.WriteWordData:
			return length == 2;
		case GpuOpKind.ReadByte:
		case GpuOpKind.ReadByteData:
			return op.ReadLen == 1;
		case GpuOpKind.ReadWordData:
			return op.ReadLen == 2;
		case GpuOpKind.ReadI2cBlock:
		case GpuOpKind.RawRead:
			if (op.ReadLen >= 1)
			{
				return op.ReadLen <= 32;
			}
			return false;
		default:
			return false;
		}
	}

	public bool AllowsShape(in GpuOp op, GpuAllowRow row)
	{
		if (!WithinGlobalCeilings(in op))
		{
			return false;
		}
		ReadOnlyMemory<byte> data;
		switch (Kind)
		{
		case ShapeKind.AuraLegacy:
		case ShapeKind.MsiV1:
		case ShapeKind.SapphireV3:
		{
			GpuOpKind kind2 = op.Kind;
			if (kind2 == GpuOpKind.ReadByteData || kind2 == GpuOpKind.WriteByteData)
			{
				return true;
			}
			return false;
		}
		case ShapeKind.MsiV2:
		{
			GpuOpKind kind = op.Kind;
			if (kind != GpuOpKind.ReadByteData && kind != GpuOpKind.WriteByteData)
			{
				if (op.Kind == GpuOpKind.WriteI2cBlock && op.Reg >= 39 && op.Reg <= 41)
				{
					data = op.Data;
					return data.Length == 3;
				}
				return false;
			}
			return true;
		}
		case ShapeKind.Ene:
		{
			int num;
			switch (op.Kind)
			{
			case GpuOpKind.ReadByte:
				return true;
			case GpuOpKind.ReadByteData:
				return true;
			case GpuOpKind.WriteByteData:
				return true;
			case GpuOpKind.WriteWordData:
				return op.Reg == 0;
			case GpuOpKind.WriteSmbusBlock:
				if (op.Reg == 3)
				{
					data = op.Data;
					if (data.Length >= 1)
					{
						data = op.Data;
						num = ((data.Length <= 3) ? 1 : 0);
						goto IL_011d;
					}
				}
				num = 0;
				goto IL_011d;
			default:
				{
					return false;
				}
				IL_011d:
				return (byte)num != 0;
			}
		}
		case ShapeKind.Fusion1:
			if (op.Kind == GpuOpKind.RawWrite && (row.WriteLen == 4 || row.WriteLen == 8))
			{
				data = op.Data;
				if (data.Length == row.WriteLen)
				{
					return true;
				}
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				return op.ReadLen == 4;
			}
			return false;
		case ShapeKind.Fusion2:
			if (op.Kind == GpuOpKind.RawWrite)
			{
				data = op.Data;
				if (data.Length == 8)
				{
					return true;
				}
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				return op.ReadLen == 4;
			}
			return false;
		case ShapeKind.Fusion2Elite:
			if (IsEliteRow(row))
			{
				if (op.Kind != GpuOpKind.RawRead || op.ReadLen != 4)
				{
					if (op.Kind == GpuOpKind.RawWrite)
					{
						data = op.Data;
						return IsEliteFrame(data.Span);
					}
					return false;
				}
				return true;
			}
			return false;
		case ShapeKind.Blackwell:
			if (op.Kind == GpuOpKind.RawWrite)
			{
				data = op.Data;
				if (data.Length == 64)
				{
					return true;
				}
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				return op.ReadLen == 4;
			}
			return false;
		case ShapeKind.ZotacTuring:
			if (op.Kind == GpuOpKind.RawWrite)
			{
				data = op.Data;
				if (data.Length == 8)
				{
					data = op.Data;
					if (data.Span[0] == 160)
					{
						return true;
					}
				}
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				return op.ReadLen == 32;
			}
			return false;
		case ShapeKind.ZotacV2:
		{
			bool flag = op.Kind == GpuOpKind.RawWrite;
			if (flag)
			{
				data = op.Data;
				int length = data.Length;
				flag = ((length == 8 || length == 21) ? true : false);
			}
			if (flag)
			{
				data = op.Data;
				if (data.Span[0] == 160)
				{
					return true;
				}
			}
			if (op.Kind == GpuOpKind.RawRead)
			{
				return op.ReadLen == 32;
			}
			return false;
		}
		case ShapeKind.ZotacRtx50:
			if ((op.Kind != GpuOpKind.WriteByteData || ((op.Reg < 32 || op.Reg > 47) && op.Reg != 23)) && (op.Kind != GpuOpKind.ReadByteData || op.Reg != 16))
			{
				if (op.Kind == GpuOpKind.ReadI2cBlock && op.Reg == 240)
				{
					return op.ReadLen == 32;
				}
				return false;
			}
			return true;
		case ShapeKind.Zotac4A:
			if (op.Reg == 90)
			{
				if (op.Kind != GpuOpKind.ReadI2cBlock || op.ReadLen != 32)
				{
					if (op.Kind == GpuOpKind.WriteI2cBlock)
					{
						data = op.Data;
						return data.Length == 10;
					}
					return false;
				}
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public bool IdentityAllows(in GpuOp op, GpuAllowRow row)
	{
		if (!AllowsShape(in op, row))
		{
			return false;
		}
		switch (Kind)
		{
		case ShapeKind.AuraLegacy:
			if (op.Kind == GpuOpKind.ReadByteData)
			{
				if (op.Reg != 32)
				{
					return op.Reg == 33;
				}
				return true;
			}
			return false;
		case ShapeKind.Ene:
			if (op.Kind != 0)
			{
				if (op.Kind == GpuOpKind.ReadByteData)
				{
					if (op.Reg != 0)
					{
						if (op.Reg >= 160)
						{
							return op.Reg <= 175;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		case ShapeKind.MsiV1:
		case ShapeKind.MsiV2:
			if (op.Kind == GpuOpKind.ReadByteData)
			{
				return op.Reg == 34;
			}
			return false;
		case ShapeKind.SapphireV3:
			if (op.Kind == GpuOpKind.ReadByteData)
			{
				return Array.IndexOf(SapphireIdentityRegs, op.Reg) >= 0;
			}
			return false;
		case ShapeKind.Fusion1:
		case ShapeKind.Fusion2:
		case ShapeKind.Fusion2Elite:
			if (op.Kind != GpuOpKind.RawRead)
			{
				if (op.Kind == GpuOpKind.RawWrite)
				{
					return IsFrame(op.Data.Span, 171, -1);
				}
				return false;
			}
			return true;
		case ShapeKind.Blackwell:
			if (op.Kind != GpuOpKind.RawRead)
			{
				if (op.Kind == GpuOpKind.RawWrite)
				{
					return IsFrame(op.Data.Span, 16, 1);
				}
				return false;
			}
			return true;
		case ShapeKind.ZotacTuring:
			return op.Kind == GpuOpKind.RawRead;
		case ShapeKind.ZotacV2:
			if (op.Kind != GpuOpKind.RawRead)
			{
				if (op.Kind == GpuOpKind.RawWrite && op.Data.Length == 8)
				{
					if (!IsFrame(op.Data.Span, 160, 241))
					{
						return IsZotacStateQuery(op.Data.Span);
					}
					return true;
				}
				return false;
			}
			return true;
		case ShapeKind.ZotacRtx50:
			if (op.Kind != GpuOpKind.ReadByteData)
			{
				return op.Kind == GpuOpKind.ReadI2cBlock;
			}
			return true;
		case ShapeKind.Zotac4A:
			return op.Kind == GpuOpKind.ReadI2cBlock;
		default:
			return false;
		}
	}

	private static bool IsZotacStateQuery(ReadOnlySpan<byte> d)
	{
		if (d.Length == 8 && d[0] == 160 && d[1] == 240 && d[2] == 0 && d[3] == 0 && d[4] == 0 && d[5] == 0 && d[6] <= 7)
		{
			return d[7] == 0;
		}
		return false;
	}

	private static bool IsEliteRow(GpuAllowRow r)
	{
		if (r.Family == RgbFamily.GigabyteGpu && r.Variant == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dy() && r.Quad.ToString() == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dZ() && r.Bus == GpuBusType.Nv && r.Addr7 == 113 && r.Layout == _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.dz())
		{
			return r.WriteLen == 8;
		}
		return false;
	}

	private static bool IsEliteFrame(ReadOnlySpan<byte> d)
	{
		if (d.Length != 8)
		{
			return false;
		}
		if (IsFrame(d, 171, -1))
		{
			return true;
		}
		if (d[0] == 136)
		{
			if (d[1] == 1 && d[2] == 6 && d[3] == 99 && d[4] == 8 && d[5] <= 7 && d[6] == 0)
			{
				return d[7] == 0;
			}
			return false;
		}
		if (d[1] != 1)
		{
			return false;
		}
		if (d[0] == 176)
		{
			return true;
		}
		byte b = d[0];
		if (b == 177 || b == 188)
		{
			if (d[5] == 0 && d[6] == 0)
			{
				return d[7] == 0;
			}
			return false;
		}
		b = d[0];
		if (((uint)(b - 178) <= 1u || (uint)(b - 189) <= 2u) && d[2] == 0 && d[3] == 0 && d[4] == 0 && d[5] == 0 && d[6] == 0)
		{
			return d[7] == 0;
		}
		return false;
	}

	public bool IsEnePointer(in GpuOp op)
	{
		if (Kind == ShapeKind.Ene && op.Kind == GpuOpKind.WriteWordData)
		{
			return op.Reg == 0;
		}
		return false;
	}

	public bool IsEneDataOp(in GpuOp op)
	{
		if (Kind == ShapeKind.Ene)
		{
			if ((op.Kind != GpuOpKind.ReadByteData || op.Reg != 129) && (op.Kind != GpuOpKind.WriteByteData || op.Reg != 1))
			{
				if (op.Kind == GpuOpKind.WriteSmbusBlock)
				{
					return op.Reg == 3;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static int EneRegister(in GpuOp pointer)
	{
		ReadOnlySpan<byte> span = pointer.Data.Span;
		if (span.Length != 2)
		{
			return -1;
		}
		return (span[0] << 8) | span[1];
	}

	public bool IsSave(in GpuOp op)
	{
		ReadOnlyMemory<byte> data;
		switch (Kind)
		{
		case ShapeKind.MsiV1:
		case ShapeKind.MsiV2:
			if (op.Kind == GpuOpKind.WriteByteData)
			{
				return op.Reg == 63;
			}
			return false;
		case ShapeKind.AuraLegacy:
			if (op.Kind == GpuOpKind.WriteByteData)
			{
				return op.Reg == 14;
			}
			return false;
		case ShapeKind.Fusion1:
		case ShapeKind.Fusion2:
		case ShapeKind.Fusion2Elite:
			if (op.Kind == GpuOpKind.RawWrite)
			{
				data = op.Data;
				if (data.Length >= 1)
				{
					data = op.Data;
					return data.Span[0] == 170;
				}
			}
			return false;
		case ShapeKind.Blackwell:
			if (op.Kind == GpuOpKind.RawWrite)
			{
				data = op.Data;
				if (data.Length == 64)
				{
					data = op.Data;
					if (data.Span[0] == 19)
					{
						data = op.Data;
						return data.Span[1] == 1;
					}
				}
			}
			return false;
		default:
			return false;
		}
	}

	public bool IsSavePair(in GpuOp pointer, in GpuOp data)
	{
		if (!IsEnePointer(in pointer))
		{
			return false;
		}
		int num = EneRegister(in pointer);
		ReadOnlyMemory<byte> data2;
		if (data.Kind == GpuOpKind.WriteByteData && data.Reg == 1)
		{
			if (num == 32928)
			{
				data2 = data.Data;
				return data2.Span[0] == 170;
			}
			return false;
		}
		if (data.Kind == GpuOpKind.WriteSmbusBlock)
		{
			if (num <= 32928)
			{
				data2 = data.Data;
				return 32928 < num + data2.Length;
			}
			return false;
		}
		return false;
	}

	public bool IsEneHardDenied(in GpuOp pointer, in GpuOp data)
	{
		if (!IsEnePointer(in pointer) || !data.IsWrite)
		{
			return false;
		}
		int num = EneRegister(in pointer);
		int num2 = ((data.Kind != GpuOpKind.WriteSmbusBlock) ? 1 : data.Data.Length);
		if (num <= 33017)
		{
			return 33016 < num + num2;
		}
		return false;
	}

	private static bool IsFrame(ReadOnlySpan<byte> d, int b0, int b1)
	{
		if (d.Length < 1 || d[0] != b0)
		{
			return false;
		}
		int num = 1;
		if (b1 >= 0)
		{
			if (d.Length < 2 || d[1] != b1)
			{
				return false;
			}
			num = 2;
		}
		for (int i = num; i < d.Length; i++)
		{
			if (d[i] != 0)
			{
				return false;
			}
		}
		return true;
	}
}
