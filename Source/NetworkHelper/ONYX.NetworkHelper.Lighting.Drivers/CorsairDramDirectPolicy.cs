using System;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class CorsairDramDirectPolicy : SmbusRegisterPolicy
{
	public const int SecondBlockLen = 6;

	public static readonly CorsairDramDirectPolicy Instance = new CorsairDramDirectPolicy();

	private CorsairDramDirectPolicy()
	{
	}

	public override bool AllowsRead(byte reg)
	{
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		if (p != SmbusProtocol.BlockData)
		{
			return false;
		}
		if (reg != 49 || data.Length != 32)
		{
			if (reg == 50)
			{
				return data.Length == 6;
			}
			return false;
		}
		return true;
	}

	public override bool IsSaveShaped(byte reg, ReadOnlySpan<byte> data)
	{
		return reg == 130;
	}
}
