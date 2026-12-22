using System;
using System.Collections.Generic;
using System.Linq;
using ONYX.Rgb;

namespace ONYX.NetworkHelper.Lighting.Drivers;

internal sealed class LegacyCorsairDramReadPolicy : SmbusRegisterPolicy
{
	public static readonly LegacyCorsairDramReadPolicy Instance = new LegacyCorsairDramReadPolicy();

	public override bool AllowsRead(byte reg)
	{
		if (reg >= 160)
		{
			return reg <= 175;
		}
		return false;
	}

	public override bool AllowsWrite(byte reg, SmbusProtocol p, ReadOnlySpan<byte> data)
	{
		return false;
	}

	public override bool AllowsBatch(IReadOnlyList<SmbusOp> ops)
	{
		return ops.All((SmbusOp op) => !op.Write && op.Protocol == SmbusProtocol.ByteData);
	}
}
