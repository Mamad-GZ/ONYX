using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairDramInfoPolicy : SmbusRegisterPolicy
{
	public const byte RegSelectInfo = 97;

	public const byte RegStartTransfer = 33;

	public const byte RegReadNext = 64;

	public const byte RegBufferCrc = 66;

	public const byte RegFamily = 67;

	public const byte RegProtocol = 68;

	public const byte RegCommit = 130;

	public static readonly CorsairDramInfoPolicy Instance = new CorsairDramInfoPolicy();

	private CorsairDramInfoPolicy()
	{
	}

	public override bool AllowsRead(byte reg)
	{
		if (reg == 64 || (uint)(reg - 66) <= 2u)
		{
			return true;
		}
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (p == SmbusProtocol.ByteData && data.Length == 1 && data[0] == 0)
		{
			if (reg != 97)
			{
				return reg == 33;
			}
			return true;
		}
		return false;
	}

	public override bool IsSaveShaped(byte reg, ReadOnlySpan<byte> data)
	{
		return reg == 130;
	}
}
