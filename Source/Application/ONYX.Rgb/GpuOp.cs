using System;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

namespace ONYX.Rgb;

public readonly struct GpuOp
{
	public GpuOpKind Kind { get; }

	public byte Reg { get; }

	public ReadOnlyMemory<byte> Data { get; }

	public int ReadLen { get; }

	public bool IsWrite
	{
		get
		{
			if ((uint)(Kind - 4) <= 4u)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsRead => !IsWrite;

	public bool IsRaw
	{
		get
		{
			GpuOpKind kind = Kind;
			if (kind == GpuOpKind.ReadByte || (uint)(kind - 8) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	private GpuOp(GpuOpKind kind, byte reg, ReadOnlyMemory<byte> data, int readLen)
	{
		Kind = kind;
		Reg = reg;
		Data = data;
		ReadLen = readLen;
	}

	public static GpuOp ReadByteData(byte reg)
	{
		return new GpuOp(GpuOpKind.ReadByteData, reg, ReadOnlyMemory<byte>.Empty, 1);
	}

	public static GpuOp WriteByteData(byte reg, byte v)
	{
		return new GpuOp(GpuOpKind.WriteByteData, reg, new byte[1] { v }, 0);
	}

	public static GpuOp ReadByte()
	{
		return new GpuOp(GpuOpKind.ReadByte, 0, ReadOnlyMemory<byte>.Empty, 1);
	}

	public static GpuOp WriteWordData(byte reg, ushort v)
	{
		return new GpuOp(GpuOpKind.WriteWordData, reg, new byte[2]
		{
			(byte)(v & 0xFFu),
			(byte)(v >> 8)
		}, 0);
	}

	public static GpuOp WriteSmbusBlock(byte reg, ReadOnlyMemory<byte> d)
	{
		return new GpuOp(GpuOpKind.WriteSmbusBlock, reg, d.ToArray(), 0);
	}

	public static GpuOp WriteI2cBlock(byte reg, ReadOnlyMemory<byte> d)
	{
		return new GpuOp(GpuOpKind.WriteI2cBlock, reg, d.ToArray(), 0);
	}

	public static GpuOp RawWrite(ReadOnlyMemory<byte> d)
	{
		return new GpuOp(GpuOpKind.RawWrite, 0, d.ToArray(), 0);
	}

	public static GpuOp RawRead(int len)
	{
		return new GpuOp(GpuOpKind.RawRead, 0, ReadOnlyMemory<byte>.Empty, len);
	}

	public static GpuOp ReadWordData(byte reg)
	{
		return new GpuOp(GpuOpKind.ReadWordData, reg, ReadOnlyMemory<byte>.Empty, 2);
	}

	public static GpuOp ReadI2cBlock(byte reg, int len)
	{
		return new GpuOp(GpuOpKind.ReadI2cBlock, reg, ReadOnlyMemory<byte>.Empty, len);
	}

	public override string ToString()
	{
		return Kind.ToString() + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.EM() + Reg.ToString(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dt()) + _72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.Dv() + (IsWrite ? Data.Length : ReadLen);
	}
}
