namespace ONYX.Rgb;

public readonly record struct SmbusOp(bool Write, SmbusProtocol Protocol, byte Command, byte[]? Data, int ReadLen)
{
	public static SmbusOp ReadByteData(byte cmd)
	{
		return new SmbusOp(Write: false, SmbusProtocol.ByteData, cmd, null, 1);
	}

	public static SmbusOp ReadWordData(byte cmd)
	{
		return new SmbusOp(Write: false, SmbusProtocol.WordData, cmd, null, 2);
	}

	public static SmbusOp WriteByteData(byte cmd, byte v)
	{
		return new SmbusOp(Write: true, SmbusProtocol.ByteData, cmd, new byte[1] { v }, 0);
	}

	public static SmbusOp WriteWordData(byte cmd, ushort v)
	{
		return new SmbusOp(Write: true, SmbusProtocol.WordData, cmd, new byte[2]
		{
			(byte)(v & 0xFF),
			(byte)(v >> 8)
		}, 0);
	}

	public static SmbusOp WriteBlockData(byte cmd, byte[] data)
	{
		return new SmbusOp(Write: true, SmbusProtocol.BlockData, cmd, data, 0);
	}
}
