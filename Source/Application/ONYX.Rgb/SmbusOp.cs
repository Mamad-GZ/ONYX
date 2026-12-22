using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B57366A5E_002DB9CC_002D48F5_002D835D_002D8BD9BC2F854F_007D;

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
			(byte)(v & 0xFFu),
			(byte)(v >> 8)
		}, 0);
	}

	public static SmbusOp WriteBlockData(byte cmd, byte[] data)
	{
		return new SmbusOp(Write: true, SmbusProtocol.BlockData, cmd, data, 0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fA());
		stringBuilder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.ci());
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fa());
		builder.Append(Write.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fB());
		builder.Append(Protocol.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fb());
		builder.Append(Command.ToString());
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fC());
		builder.Append(Data);
		builder.Append(_72FE237D_002D9605_002D4752_002DA462_002DBB6058576248.fc());
		builder.Append(ReadLen.ToString());
		return true;
	}
}
